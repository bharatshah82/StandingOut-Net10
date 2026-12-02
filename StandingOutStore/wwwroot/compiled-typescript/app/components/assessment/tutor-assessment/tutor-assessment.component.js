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
exports.TutorAssessmentComponent = void 0;
var core_1 = require("@angular/core");
var ngx_toastr_1 = require("ngx-toastr");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var services_1 = require("../../../services");
var platform_browser_1 = require("@angular/platform-browser");
var assessment_file_modal_component_1 = require("../assessment-file-modal/assessment-file-modal.component");
var TutorAssessmentComponent = /** @class */ (function () {
    function TutorAssessmentComponent(assessmentService, toastr, sanitizer, modalService) {
        this.assessmentService = assessmentService;
        this.toastr = toastr;
        this.sanitizer = sanitizer;
        this.modalService = modalService;
        this.courseName = "";
        this.docName = "";
        this.courseCode = "";
        this.sName = "";
        this.tName = "";
        this.sharedDate = null;
        this.completionDate = null;
        this.area = "Admin";
        this.takeValues = [
            { take: 10, name: 'Show 10' },
            { take: 25, name: 'Show 25' },
            { take: 50, name: 'Show 50' },
            { take: 100, name: 'Show 100' }
        ];
        this.searchModel = {
            courseName: '',
            sessionName: '',
            studyLevelName: '',
            tutorName: '',
            studentName: '',
            assessmentStatus: '',
            take: 10,
            startDate: null,
            page: 1,
            totalPages: 1,
            sortType: 'StartDate',
            order: 'DESC',
            filter: '',
        };
        this.results = { paged: null, data: null };
    }
    TutorAssessmentComponent.prototype.ngOnInit = function () {
        this.getAssessments();
    };
    TutorAssessmentComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getAssessments();
    };
    ;
    TutorAssessmentComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getAssessments();
    };
    ;
    TutorAssessmentComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getAssessments();
    };
    ;
    TutorAssessmentComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getAssessments();
    };
    ;
    TutorAssessmentComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    TutorAssessmentComponent.prototype.getAssessments = function () {
        var _this = this;
        $('.loading').show();
        console.log(this.searchModel);
        this.assessmentService.getAssessments(this.searchModel).subscribe({
            next: function (response) {
                $('.loading').hide();
                _this.results = response;
                _this.results.data.forEach(function (item) {
                    item.isEdit = item.assessmentStatus === 'Submitted';
                });
            },
            error: function (error) {
                $('.loading').hide();
                console.log(error);
            }
        });
    };
    TutorAssessmentComponent.prototype.getFile = function (item, type) {
        var _this = this;
        if ((item.assessmentTagId != null || item.assessmentTagId != undefined || item.assessmentTagId != '')
            && (item.fileId != null || item.fileId != undefined || item.fileId != '')) {
            $('.loading').show();
            this.assessmentService.getAssessmentFile(item.assessmentTagId, item.fileId).subscribe({
                next: function (response) {
                    if (response == null || response == undefined) {
                        _this.toastr.error('No File Found!');
                    }
                    if (type == "View") {
                        var modalRef = _this.modalService.open(assessment_file_modal_component_1.AssessmentFileModalComponent, { size: 'lg' });
                        modalRef.componentInstance.fileObj = response;
                        /*modalRef.componentInstance.fileObj.isEdit = item.assessmentStatus == 'Submitted' ? true : false;*/
                        modalRef.componentInstance.fileObj.isEdit = true;
                        modalRef.result.then(function (result) {
                        }, function (reason) {
                            console.log('dsmissed - closed no action');
                        });
                    }
                    else if (type == "Download") {
                        _this.downloadFile(response);
                    }
                },
                error: function (error) {
                    $('.loading').hide();
                    console.log(error);
                }
            });
        }
    };
    TutorAssessmentComponent.prototype.downloadFile = function (fileObj) {
        var url = "https://drive.google.com/uc?export=download&id=" + fileObj.fileId;
        var link = document.createElement('a');
        link.href = url;
        link.target = '_self';
        link.download = fileObj.name || 'download';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        $('.loading').hide();
    };
    TutorAssessmentComponent.prototype.confirmAssessment = function (assessment) {
        var _this = this;
        $('.loading').show();
        var confirmAssessment = {
            assessmentId: assessment.assessmentId,
            grade: assessment.grade,
            mark: Number(assessment.mark),
            isEdit: false
        };
        this.assessmentService.confirmAssessment(confirmAssessment).subscribe({
            next: function (response) {
                $('.loading').hide();
                _this.getAssessments();
            },
            error: function (error) {
                $('.loading').hide();
                console.log(error);
            }
        });
    };
    TutorAssessmentComponent.prototype.editAssessment = function (assessment) {
        assessment.isEdit = true;
        //$('.loading').show();
        //let confirmAssessment: ConfirmAssessment = {
        //    assessmentId: assessment.assessmentId,
        //    grade: assessment.grade,
        //    mark: Number(assessment.mark),
        //    isEdit: true
        //};
        //this.assessmentService.confirmAssessment(confirmAssessment).subscribe({
        //    next: (response) => {
        //        $('.loading').hide();
        //        this.getAssessments();
        //    },
        //    error: (error) => {
        //        $('.loading').hide();
        //        console.log(error);
        //    }
        //});
    };
    TutorAssessmentComponent.prototype.saveAssessment = function (assessment) {
        assessment.isEdit = false;
        this.confirmAssessment(assessment);
    };
    TutorAssessmentComponent.prototype.showAssessmentInfoBox = function (templateRef, assessment) {
        this.courseName = assessment.courseName;
        this.docName = assessment.assessmentName;
        this.courseCode = assessment.courseCode;
        this.sName = assessment.studentName;
        this.tName = assessment.tutorName;
        this.sharedDate = assessment.sharedDate;
        this.completionDate = assessment.completionDate;
        var modalRef = this.modalService.open(templateRef, {
            size: 'md',
            windowClass: 'left-center-modal'
        });
        modalRef.result.then(function (result) {
        }, function (reason) {
            console.log('dismissed - closed no action');
        });
    };
    TutorAssessmentComponent = __decorate([
        core_1.Component({
            selector: 'app-tutor-assessment',
            templateUrl: './tutor-assessment.component.html',
            styleUrls: ['./tutor-assessment.component.css']
        }),
        __metadata("design:paramtypes", [services_1.AssessmentService, ngx_toastr_1.ToastrService, platform_browser_1.DomSanitizer, ng_bootstrap_1.NgbModal])
    ], TutorAssessmentComponent);
    return TutorAssessmentComponent;
}());
exports.TutorAssessmentComponent = TutorAssessmentComponent;
//# sourceMappingURL=tutor-assessment.component.js.map