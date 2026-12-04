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
exports.TutorStatusComponent = void 0;
var core_1 = require("@angular/core");
var index_1 = require("../../../services/index");
var $ = require("jquery");
var environment_1 = require("../../../../environments/environment");
var dialog_1 = require("@angular/material/dialog");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var ngx_toastr_1 = require("ngx-toastr");
var utilities_alert_modal_1 = require("../../utilities/utilities-alert-modal/utilities-alert-modal");
var TutorStatusComponent = /** @class */ (function () {
    function TutorStatusComponent(modalService, dialog, tutorsService, toastr, usersService) {
        this.modalService = modalService;
        this.dialog = dialog;
        this.tutorsService = tutorsService;
        this.toastr = toastr;
        this.usersService = usersService;
        this.alertMessage = null;
        this.title = title;
        //title: string = 'Tutor Managements';
        this.takeValues = [
            { take: 10, name: 'Show 10' },
            { take: 25, name: 'Show 25' },
            { take: 50, name: 'Show 50' },
            { take: 100, name: 'Show 100' }
        ];
        this.filterOptions = ['All', 'ApprovalNotRequired', 'Approved', 'Unapproved'];
        this.searchModel = {
            take: 10,
            search: '',
            page: 1,
            totalPages: 1,
            sortType: 'User.Name',
            order: 'ASC',
            profileFilter: 'All',
            dbsFilter: 'All',
            filter: '',
        };
        this.results = { paged: null, data: null };
    }
    TutorStatusComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getTutors();
    };
    ;
    TutorStatusComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getTutors();
    };
    ;
    TutorStatusComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getTutors();
    };
    ;
    TutorStatusComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getTutors();
    };
    ;
    TutorStatusComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    TutorStatusComponent.prototype.getTutors = function () {
        var _this = this;
        debugger;
        $('.loading').show();
        this.tutorsService.getPaged(this.searchModel)
            .subscribe(function (success) {
            _this.results = success;
            if (environment_1.environment.indexPageAnchoringEnabled == true) {
                if (environment_1.environment.smoothScroll == false) {
                    //quick and snappy
                    window.scroll(0, 0);
                }
                else {
                    window.scroll({
                        top: 0,
                        left: 0,
                        behavior: 'smooth'
                    });
                }
            }
            $('.loading').hide();
        }, function (error) {
            console.log(error);
        });
    };
    ;
    TutorStatusComponent.prototype.ngOnInit = function () {
        this.getTutors();
    };
    ;
    TutorStatusComponent.prototype.onType = function (event) {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    ;
    TutorStatusComponent.prototype.approveProfileConfirm = function (tutorId) {
        var _this = this;
        var modalRef = this.modalService.open(utilities_alert_modal_1.UtilitiesAlertModal, { size: 'md' });
        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7 custom-btn-width";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7 custom-btn-width";
        //handle the response
        modalRef.result.then(function (result) {
            if (result == true) {
                _this.approveProfileConfirmed(tutorId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    TutorStatusComponent.prototype.rejectProfileConfirm = function (tutorId) {
        var _this = this;
        var modalRef = this.modalService.open(utilities_alert_modal_1.UtilitiesAlertModal, { size: 'md' });
        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Reject Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to reject this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";
        //handle the response
        modalRef.result.then(function (result) {
            if (result == true) {
                _this.rejectProfileConfirmed(tutorId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    TutorStatusComponent.prototype.approveDBSConfirm = function (tutorId) {
        var _this = this;
        var modalRef = this.modalService.open(utilities_alert_modal_1.UtilitiesAlertModal, { size: 'md' });
        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve DBS Certificate Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this DBS Certificate, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";
        //handle the response
        modalRef.result.then(function (result) {
            if (result == true) {
                _this.approveDBSConfirmed(tutorId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    TutorStatusComponent.prototype.rejectDBSConfirm = function (tutorId) {
        var _this = this;
        var modalRef = this.modalService.open(utilities_alert_modal_1.UtilitiesAlertModal, { size: 'md' });
        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Reject DBS Certificate Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to reject this DBS Certificate, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";
        //handle the response
        modalRef.result.then(function (result) {
            if (result == true) {
                _this.rejectDBSConfirmed(tutorId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    TutorStatusComponent.prototype.approveProfileConfirmed = function (tutorId) {
        var _this = this;
        $('.loading').show();
        this.tutorsService.approveProfile(tutorId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Tutor profile approve successfully');
        }, function (err) {
            _this.toastr.error('We were unable to approve the tutor profile');
        });
    };
    ;
    TutorStatusComponent.prototype.rejectProfileConfirmed = function (tutorId) {
        var _this = this;
        $('.loading').show();
        this.tutorsService.rejectProfile(tutorId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Tutor profile rejected successfully');
        }, function (err) {
            _this.toastr.error('We were unable to reject the tutor profile');
        });
    };
    ;
    TutorStatusComponent.prototype.approveDBSConfirmed = function (tutorId) {
        var _this = this;
        this.tutorsService.approveDBS(tutorId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Background check approved successfully');
        }, function (err) {
            _this.toastr.error('We were unable to approve the background check');
        });
    };
    ;
    TutorStatusComponent.prototype.rejectDBSConfirmed = function (tutorId) {
        var _this = this;
        this.tutorsService.rejectDBS(tutorId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Background check rejected successfully');
        }, function (err) {
            _this.toastr.error('We were unable to reject the background check');
        });
    };
    ;
    TutorStatusComponent.prototype.viewProfile = function (tutorId) {
        window.location.href = window.location.origin + "/tutor/" + tutorId;
    };
    TutorStatusComponent = __decorate([
        core_1.Component({
            selector: 'app-tutor-status',
            templateUrl: './tutor-status.component.html'
        }),
        __metadata("design:paramtypes", [ng_bootstrap_1.NgbModal, dialog_1.MatDialog, index_1.TutorsService, ngx_toastr_1.ToastrService, index_1.UsersService])
    ], TutorStatusComponent);
    return TutorStatusComponent;
}());
exports.TutorStatusComponent = TutorStatusComponent;
//# sourceMappingURL=tutor-status.component.js.map