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
exports.CompanyAssessmentComponent = void 0;
var core_1 = require("@angular/core");
var services_1 = require("../../../services");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var CompanyAssessmentComponent = /** @class */ (function () {
    function CompanyAssessmentComponent(assessmentService, modalService) {
        this.assessmentService = assessmentService;
        this.modalService = modalService;
        this.courseName = "";
        this.docName = "";
        this.courseCode = "";
        this.sName = "";
        this.tName = "";
        this.sharedDate = null;
        this.completionDate = null;
        this.assessmentResult = [];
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
    CompanyAssessmentComponent.prototype.ngOnInit = function () {
        this.getAssessments();
    };
    CompanyAssessmentComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getAssessments();
    };
    ;
    CompanyAssessmentComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getAssessments();
    };
    ;
    CompanyAssessmentComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getAssessments();
    };
    ;
    CompanyAssessmentComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getAssessments();
    };
    ;
    CompanyAssessmentComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    CompanyAssessmentComponent.prototype.getAssessments = function () {
        var _this = this;
        $('.loading').show();
        console.log(this.searchModel);
        this.assessmentService.getAssessments(this.searchModel).subscribe({
            next: function (response) {
                $('.loading').hide();
                debugger;
                _this.results = response;
            },
            error: function (error) {
                $('.loading').hide();
                console.log(error);
            }
        });
    };
    CompanyAssessmentComponent.prototype.showAssessmentInfoBox = function (templateRef, assessment) {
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
    CompanyAssessmentComponent = __decorate([
        core_1.Component({
            selector: 'app-company-assessment',
            templateUrl: './company-assessment.component.html',
            styleUrls: ['./company-assessment.component.css']
        }),
        __metadata("design:paramtypes", [services_1.AssessmentService, ng_bootstrap_1.NgbModal])
    ], CompanyAssessmentComponent);
    return CompanyAssessmentComponent;
}());
exports.CompanyAssessmentComponent = CompanyAssessmentComponent;
//# sourceMappingURL=company-assessment.component.js.map