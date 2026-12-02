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
exports.AssessmentFileModalComponent = void 0;
var core_1 = require("@angular/core");
var platform_browser_1 = require("@angular/platform-browser");
var $ = require("jquery");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var AssessmentFileModalComponent = /** @class */ (function () {
    function AssessmentFileModalComponent(sanitizer, activeModal) {
        this.sanitizer = sanitizer;
        this.activeModal = activeModal;
        this.showModal = false;
        this.fileObj = null;
    }
    AssessmentFileModalComponent.prototype.ngOnInit = function () {
        this.viewFile(this.fileObj);
    };
    AssessmentFileModalComponent.prototype.viewFile = function (fileObj) {
        debugger;
        var url = '';
        var mode = fileObj.isEdit ? 'edit' : 'preview';
        switch (fileObj.mimeType) {
            case 'application/vnd.google-apps.document':
            case 'application/vnd.openxmlformats-officedocument.wordprocessingml.document':
                url = "https://docs.google.com/document/d/" + fileObj.fileId + "/" + mode;
                break;
            case 'text/csv':
            case 'text/plain':
                url = "https://drive.google.com/file/d/" + fileObj.fileId + "/preview";
                break;
            case 'application/vnd.google-apps.spreadsheet':
            case 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet':
                url = "https://docs.google.com/spreadsheets/d/" + fileObj.fileId + "/" + mode;
                break;
            case 'application/vnd.google-apps.presentation':
            case 'application/vnd.openxmlformats-officedocument.presentationml.presentation':
                url = "https://docs.google.com/presentation/d/" + fileObj.fileId + "/" + mode;
                break;
            case 'application/pdf':
                url = "https://drive.google.com/file/d/" + fileObj.fileId + "/preview";
                break;
            case 'image/png':
            case 'image/jpeg':
            case 'image/jpg':
            case 'image/gif':
            case 'image/webp':
                url = "https://drive.google.com/file/d/" + fileObj.fileId + "/preview";
                break;
            default:
                url = "https://drive.google.com/file/d/" + fileObj.fileId + "/preview";
                break;
        }
        this.fileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
        this.showModal = true;
        $('.loading').hide();
    };
    AssessmentFileModalComponent.prototype.closeModal = function () {
        this.activeModal.close(null);
    };
    ;
    AssessmentFileModalComponent = __decorate([
        core_1.Component({
            selector: 'app-assessment-file-modal',
            templateUrl: './assessment-file-modal.component.html',
            styleUrls: ['./assessment-file-modal.component.css']
        }),
        __metadata("design:paramtypes", [platform_browser_1.DomSanitizer, ng_bootstrap_1.NgbActiveModal])
    ], AssessmentFileModalComponent);
    return AssessmentFileModalComponent;
}());
exports.AssessmentFileModalComponent = AssessmentFileModalComponent;
//# sourceMappingURL=assessment-file-modal.component.js.map