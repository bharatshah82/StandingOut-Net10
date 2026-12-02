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
exports.CompanyIndexComponent = void 0;
var core_1 = require("@angular/core");
var services_1 = require("../../../services");
var dialog_1 = require("@angular/material/dialog");
var ngx_toastr_1 = require("ngx-toastr");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var environment_1 = require("../../../../environments/environment");
var utilities_alert_modal_1 = require("../../utilities/utilities-alert-modal/utilities-alert-modal");
var tutor_list_component_1 = require("./tutor-list.component");
var CompanyIndexComponent = /** @class */ (function () {
    function CompanyIndexComponent(modalService, dialog, toastr, companysService) {
        this.modalService = modalService;
        this.dialog = dialog;
        this.toastr = toastr;
        this.companysService = companysService;
        this.alertMessage = null;
        this.title = title;
        this.takeValues = [
            { take: 10, name: 'Show 10' },
            { take: 25, name: 'Show 25' },
            { take: 50, name: 'Show 50' },
            { take: 100, name: 'Show 100' }
        ];
        this.searchModel = {
            take: 10,
            search: '',
            page: 1,
            totalPages: 1,
            sortType: 'Name',
            order: 'ASC',
            filter: '',
        };
        this.results = { paged: null, data: null };
    }
    CompanyIndexComponent.prototype.getCompanies = function () {
        var _this = this;
        $('.loading').show();
        this.companysService.getCompanys(this.searchModel)
            .subscribe(function (success) {
            _this.companies = success;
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
        });
    };
    CompanyIndexComponent.prototype.ngOnInit = function () {
        this.getCompanies();
    };
    CompanyIndexComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getCompanies();
    };
    ;
    CompanyIndexComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getCompanies();
    };
    ;
    CompanyIndexComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getCompanies();
    };
    ;
    CompanyIndexComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getCompanies();
    };
    ;
    CompanyIndexComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    CompanyIndexComponent.prototype.onType = function (event) {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    ;
    CompanyIndexComponent.prototype.approveProfileConfirm = function (companyId) {
        var _this = this;
        var modalRef = this.modalService.open(utilities_alert_modal_1.UtilitiesAlertModal, { size: 'md' });
        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";
        //handle the response
        modalRef.result.then(function (result) {
            if (result == true) {
                _this.approveProfileConfirmed(companyId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    CompanyIndexComponent.prototype.rejectProfileConfirm = function (companyId) {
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
                _this.rejectProfileConfirmed(companyId);
            }
        }, function (reason) {
            console.log('dsmissed - closed no action');
        });
    };
    ;
    CompanyIndexComponent.prototype.approveProfileConfirmed = function (companyId) {
        var _this = this;
        $('.loading').show();
        this.companysService.approveProfile(companyId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Company profile approve successfully');
        }, function (err) {
            _this.toastr.error('We were unable to approve the company profile');
        });
    };
    ;
    CompanyIndexComponent.prototype.rejectProfileConfirmed = function (companyId) {
        var _this = this;
        $('.loading').show();
        this.companysService.rejectProfile(companyId).subscribe(function (success) {
            _this.ngOnInit();
            _this.toastr.success('Company profile rejected successfully');
        }, function (err) {
            _this.toastr.error('We were unable to reject the company profile');
        });
    };
    ;
    CompanyIndexComponent.prototype.viewProfile = function (companyId) {
        debugger;
        //window.location.href = window.location.origin + "/company/" + companyId;
        window.open(window.location.origin + '/company/' + companyId, '_blank');
    };
    //Company Tuotrs
    CompanyIndexComponent.prototype.showTutors = function (companyId, name) {
        var dialogRef = this.dialog.open(tutor_list_component_1.TutorList, {
            maxWidth: '80vw',
            //width: '100%',
            maxHeight: '75%',
            panelClass: ["myClass"],
            autoFocus: false,
            data: {
                companyId: companyId,
                name: name,
            }
        });
    };
    CompanyIndexComponent = __decorate([
        core_1.Component({
            selector: 'app-company-index',
            templateUrl: './company-index.component.html',
        }),
        __metadata("design:paramtypes", [ng_bootstrap_1.NgbModal, dialog_1.MatDialog, ngx_toastr_1.ToastrService, services_1.CompanyService])
    ], CompanyIndexComponent);
    return CompanyIndexComponent;
}());
exports.CompanyIndexComponent = CompanyIndexComponent;
//# sourceMappingURL=company-index.component.js.map