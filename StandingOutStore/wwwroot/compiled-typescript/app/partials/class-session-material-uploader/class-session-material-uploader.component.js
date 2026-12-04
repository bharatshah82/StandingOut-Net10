"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.ClassSessionMaterialUploaderComponent = void 0;
var core_1 = require("@angular/core");
var services_1 = require("../../services");
var ng2_file_upload_1 = require("ng2-file-upload");
var helpers_1 = require("../../helpers");
var ngx_toastr_1 = require("ngx-toastr");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var document_permission_modal_component_1 = require("../../components/documents/document-permission-modal/document-permission-modal.component");
var document_assessment_modal_component_1 = require("../../components/documents/document-assessment-modal/document-assessment-modal.component");
var http_1 = require("@angular/common/http");
var rxjs_1 = require("rxjs");
var ClassSessionMaterialUploaderComponent = /** @class */ (function () {
    function ClassSessionMaterialUploaderComponent(sessionDocumentsService, assessmentService, toastr, modalService, http) {
        this.sessionDocumentsService = sessionDocumentsService;
        this.assessmentService = assessmentService;
        this.toastr = toastr;
        this.modalService = modalService;
        this.http = http;
        this.serviceHelper = new helpers_1.ServiceHelper();
        this.type = '';
        this.classSessionId = '';
        this.tutorUserId = '';
        this.sessionStartDate = '';
        this.emitLoaded = new core_1.EventEmitter();
        this.sessionDocuments = [];
        this.assessmentTag = [];
        this.uploader = new ng2_file_upload_1.FileUploader({ autoUpload: false, removeAfterUpload: false, queueLimit: 50 });
        //public uploader: FileUploader = new FileUploader({ url: this.serviceHelper.baseApi + `/api/sessionDocuments/${this.type}/upload/` + this.classSessionId, method: 'POST' });
        this.dropZoneOver = false;
        this.uploaderShow = true;
    }
    ClassSessionMaterialUploaderComponent.prototype.ngOnInit = function () {
        var _this = this;
        this.uploader.options.url =
            this.serviceHelper.baseApi +
                ("/api/sessionDocuments/" + this.type + "/upload/") +
                this.classSessionId;
        rxjs_1.forkJoin({
            files: this.sessionDocumentsService.getFiles(this.classSessionId, this.type),
            tags: this.assessmentService.getAssessmentTag(this.classSessionId, this.type)
        }).subscribe({
            next: function (response) {
                _this.sessionDocuments = response.files;
                _this.assessmentTag = response.tags;
                _this.sessionDocuments.forEach(function (sessionDocument) {
                    sessionDocument.isChecked = _this.assessmentTag.some(function (x) { return x.fileId === sessionDocument.id; });
                });
                _this.emitLoaded.emit(true);
            },
            error: function (error) {
                console.log(error);
            }
        });
    };
    ClassSessionMaterialUploaderComponent.prototype.fileOver = function (e) {
        debugger;
        this.dropZoneOver = e;
    };
    ClassSessionMaterialUploaderComponent.prototype.fileDropped = function (e, type) {
        var _this = this;
        if (this.isOne2One && type == "Shared") {
            this.toastr.error('One2One lesson not allow to upload shared document');
            return;
        }
        if (this.uploader.queue.length === 0)
            return;
        $('.loading').show();
        this.uploaderShow = false;
        var formData = new FormData();
        // ⭐ Append ALL files
        this.uploader.queue.forEach(function (item) { formData.append('file', item._file); });
        var uploadUrl = this.serviceHelper.baseApi + ("/api/sessionDocuments/" + this.type + "/upload/") + this.classSessionId;
        // ⭐ Single API Call
        this.http.post(uploadUrl, formData)
            .subscribe({
            next: function () {
                $('.loading').hide();
                _this.uploader.clearQueue();
                _this.uploaderShow = true;
                _this.ngOnInit();
            },
            error: function () {
                $('.loading').hide();
                _this.toastr.error('We were unable to upload your document');
                _this.uploaderShow = true;
            }
        });
    };
    ClassSessionMaterialUploaderComponent.prototype.deleteSessionDocument = function (sessionDocument) {
        var _this = this;
        $('.loading').show();
        this.sessionDocumentsService.delete(this.classSessionId, sessionDocument.id)
            .subscribe(function (success) {
            _this.toastr.error('Document removed successfully');
            _this.ngOnInit();
        }, function (error) {
        });
    };
    ;
    ClassSessionMaterialUploaderComponent.prototype.sharedPermissions = function (sessionDocument) {
        this.toastr.warning('This feature is coming soon!');
        return;
    };
    ClassSessionMaterialUploaderComponent.prototype.setPermissions = function (sessionDocument) {
        var _this = this;
        debugger;
        var modalRef = this.modalService.open(document_permission_modal_component_1.DocumentPermissionModalComponent, { size: 'lg' });
        //set any variables
        modalRef.componentInstance.fileIds = [sessionDocument.id];
        modalRef.componentInstance.type = this.type;
        modalRef.componentInstance.classSessionId = this.classSessionId;
        //handle the response
        modalRef.result.then(function (result) {
            _this.ngOnInit();
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    ClassSessionMaterialUploaderComponent.prototype.onCheckboxChange = function (event, sessionDocument) {
        var _this = this;
        debugger;
        if (event.target.checked) {
            var modalRef = this.modalService.open(document_assessment_modal_component_1.DocumentAssessmentModalComponent, { size: 'lg' });
            modalRef.componentInstance.documentTitle = this.truncateFileName(sessionDocument.name, "Master");
            modalRef.componentInstance.tutorName = this.tutorName;
            modalRef.componentInstance.shareDate = this.sessionStartDate;
            modalRef.result.then(function (result) {
                result.classSessionId = _this.classSessionId;
                result.tutorUserId = _this.tutorUserId;
                result.folderName = _this.type;
                result.fileId = sessionDocument.id;
                result.shareDate = _this.sessionStartDate;
                $('.loading').show();
                _this.assessmentService.upsertAssessmentTag(result)
                    .subscribe(function (res) {
                    $('.loading').hide();
                    sessionDocument.isChecked = true;
                    _this.toastr.success('Assessment tag upsert successfully');
                }, function (error) {
                    $('.loading').hide();
                    sessionDocument.isChecked = false;
                    _this.toastr.error('Something went wrong');
                });
            }, function (reason) {
                sessionDocument.isChecked = false;
                console.log('dsmissed - closed no action');
            });
        }
        else if (sessionDocument.id && this.classSessionId != '') {
            //alert(this.type + "---" + sessionDocument.id + "---" + this.classSessionId)
            this.assessmentService.removeAssessmentTagByFileId(sessionDocument.id)
                .subscribe(function (success) {
                sessionDocument.isChecked = false;
                $('.loading').hide();
                _this.toastr.error('Assessment tag removed');
            }, function (error) {
                $('.loading').hide();
                _this.toastr.error('Something went wrong');
            });
        }
    };
    ClassSessionMaterialUploaderComponent.prototype.truncateFileName = function (fileName, type) {
        if (!fileName)
            return '';
        var limit = 40;
        if (type == "Master")
            limit = 28;
        var lastDotIndex = fileName.lastIndexOf('.');
        // No extension found
        if (lastDotIndex === -1) {
            return fileName.length > limit
                ? fileName.substring(0, limit) + '...'
                : fileName;
        }
        var name = fileName.substring(0, lastDotIndex);
        var extension = fileName.substring(lastDotIndex);
        return name.length > limit
            ? name.substring(0, limit) + '...' + extension
            : fileName;
    };
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], ClassSessionMaterialUploaderComponent.prototype, "isOne2One", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "titleInput", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "subtitleInput", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "iconImg", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "type", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "classSessionId", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "tutorName", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "tutorUserId", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], ClassSessionMaterialUploaderComponent.prototype, "sessionStartDate", void 0);
    __decorate([
        core_1.Output(),
        __metadata("design:type", Object)
    ], ClassSessionMaterialUploaderComponent.prototype, "emitLoaded", void 0);
    ClassSessionMaterialUploaderComponent = __decorate([
        core_1.Component({
            selector: 'app-class-session-material-uploader',
            templateUrl: './class-session-material-uploader.component.html',
            styleUrls: ['./class-session-material-uploader.component.scss']
        }),
        __metadata("design:paramtypes", [services_1.SessionDocumentsService, services_1.AssessmentService, ngx_toastr_1.ToastrService, ng_bootstrap_1.NgbModal, http_1.HttpClient])
    ], ClassSessionMaterialUploaderComponent);
    return ClassSessionMaterialUploaderComponent;
}());
exports.ClassSessionMaterialUploaderComponent = ClassSessionMaterialUploaderComponent;
//# sourceMappingURL=class-session-material-uploader.component.js.map