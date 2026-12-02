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
exports.SessionRequestIndexComponent = void 0;
var core_1 = require("@angular/core");
var index_1 = require("../../../services/index");
var calender_scheduler_component_1 = require("../../calender-scheduler/calender-scheduler.component");
var $ = require("jquery");
var ngx_toastr_1 = require("ngx-toastr");
var dialog_1 = require("@angular/material/dialog");
var helpers_1 = require("../../../helpers");
var sweetalert2_1 = require("sweetalert2");
var SessionRequestIndexComponent = /** @class */ (function () {
    function SessionRequestIndexComponent(dialog, tutorsService, coursesService, companyService, toastr, utilities) {
        this.dialog = dialog;
        this.tutorsService = tutorsService;
        this.coursesService = coursesService;
        this.companyService = companyService;
        this.toastr = toastr;
        this.utilities = utilities;
        this.changeTab = new core_1.EventEmitter();
        this.stripeCountry = stripeCountry;
        this.alertMessage = alertMessage;
        this.selectedTutorsData = [];
        this.isBookedSlotVisible = true;
        this.fromSettingPage = false;
        this.editSlot = false;
        this.showCalender = false;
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
            sortType: 'StartDate',
            order: 'DESC',
            filter: '',
        };
        this.results = { paged: null, data: null };
        this.canActionTaken = true;
    }
    SessionRequestIndexComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getSessionRequest();
    };
    ;
    SessionRequestIndexComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getSessionRequest();
    };
    ;
    SessionRequestIndexComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getSessionRequest();
    };
    ;
    SessionRequestIndexComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getSessionRequest();
    };
    ;
    SessionRequestIndexComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    SessionRequestIndexComponent.prototype.getSessionRequest = function () {
        var _this = this;
        $('.loading').show();
        this.coursesService.getSessionRequest(this.searchModel)
            .subscribe(function (success) {
            debugger;
            _this.results = success;
            //for (let i = 0; i < success.data.length; i++) {
            //    if (success.data[i]) {
            //        this.results.data[i].price = 0;
            //    }
            //}
            $('.loading').hide();
        }, function (error) {
            console.log(error);
        });
    };
    ;
    SessionRequestIndexComponent.prototype.getTutorAvailability = function (tutorId) {
        var _this = this;
        debugger;
        $('.loading').show();
        this.companyService.getTutorAvailabilities(tutorId)
            .subscribe(function (success) {
            if (success != null) {
                _this.selectedTutorsData = success;
                _this.showCalender = true;
                $('.loading').hide();
            }
        }, function (error) {
        });
    };
    SessionRequestIndexComponent.prototype.ngOnInit = function () {
        this.searchModel.order = this.filter == 'upcoming' ? 'ASC' : 'DESC';
        this.searchModel.filter = this.filter;
        /* this.canActionTaken = this.actionTaken;*/
        this.getSessionRequest();
    };
    ;
    SessionRequestIndexComponent.prototype.onType = function (event) {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    ;
    SessionRequestIndexComponent.prototype.onGetInfo = function (item) {
        console.log(item);
        sweetalert2_1.default.fire({
            html: "\n                   <div  style=\"text-align: left;\">\n                       <h3>Request User Info</h3>\n                       <p style=\"color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;\">\n                           <span style=\"font-weight:700;\">Name:</span> " + item.requestUserName + "\n                       </p>\n                       <p style=\"color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;\">\n                           <span style=\"font-weight:700;\">Email:</span>" + item.requestUserEmail + "\n                       </p>\n                       <p style=\"color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;\">\n                           <span style=\"font-weight:700;\">Contact No:</span> " + item.requestUserContactNo + "\n                       </p>\n                   </div>\n                  ",
            width: '300px',
            padding: '10px',
            //position: "top-end",
            //showCancelButton: true,
            //cancelButtonText: "Ok",
            //cancelButtonColor: "#3085d6"
        });
    };
    SessionRequestIndexComponent.prototype.onShowCalender = function (item) {
        this.getTutorAvailability(item.tutorId);
    };
    SessionRequestIndexComponent.prototype.onCourseCreate = function (item) {
        var _this = this;
        debugger;
        if (!item.sessionRequestId || item.pricePerPerson == null || item.pricePerPerson < 0) {
            this.toastr.error('Enter a valid lesson price.');
            return;
        }
        sweetalert2_1.default.fire({
            title: "Confirm Lesson Price",
            html: "\n                                    <div style=\"text-align: left; line-height: 1.6;\">\n                                        <p>Please check the lesson price before continuing.</p>\n\n                                        <p>\n                                            <strong>If you are taking payment externally?</strong><br>\n                                            Click <strong>Edit Price</strong> and set the lesson price to <strong>" + stripeCountry.currencySymbol + "0</strong>.\n                                        </p>\n\n                                        <p>\n                                            <strong>If you are taking payment through 2utoring?</strong><br>\n                                            Check that the displayed price is correct. If it is, click\n                                            <strong>Continue</strong>. If you need to change it, click\n                                            <strong>Edit Price</strong>.\n                                        </p>\n                                    </div>\n                                ",
            icon: "info",
            position: "top-end",
            showCancelButton: true,
            confirmButtonText: "Edit Price",
            cancelButtonText: "Continue",
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33"
        }).then(function (result) {
            if (result.isConfirmed) {
                debugger;
                setTimeout(function () {
                    var input = document.getElementById(item.sessionRequestId);
                    if (input) {
                        input.focus();
                        input.select();
                    }
                }, 400);
            }
            else {
                var request = { sessionRequestId: item.sessionRequestId, pricePerPerson: item.pricePerPerson };
                $('#create-course-loding').show();
                _this.coursesService.createCourseFromSessionRequest(request).subscribe(function (response) {
                    debugger;
                    $('#create-course-loding').hide();
                    if (response.length == 0) {
                        _this.toastr.success('Course created successfully.');
                        _this.getSessionRequest();
                        _this.changeTab.emit(1);
                    }
                    else {
                        _this.toastr.error(response[0]);
                    }
                }, function (error) {
                    $('#create-course-loding').hide();
                });
            }
        });
    };
    SessionRequestIndexComponent.prototype.onRequestDelete = function (item) {
        var _this = this;
        debugger;
        if (!item.sessionRequestId) {
            this.toastr.error('Session request id is required.');
            return;
        }
        this.coursesService
            .deleteSessionRequest(item.sessionRequestId)
            .subscribe(function (response) {
            $('.loading').hide();
            _this.toastr.success('Session request deleted successfully.');
            _this.getSessionRequest();
        }, function (error) {
            $('.loading').hide();
        });
    };
    __decorate([
        core_1.Output(),
        __metadata("design:type", Object)
    ], SessionRequestIndexComponent.prototype, "changeTab", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", String)
    ], SessionRequestIndexComponent.prototype, "filter", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], SessionRequestIndexComponent.prototype, "isCompany", void 0);
    __decorate([
        core_1.ViewChild('calendarRef', { static: false }),
        __metadata("design:type", calender_scheduler_component_1.CalenderSchedulerComponent)
    ], SessionRequestIndexComponent.prototype, "calendarRef", void 0);
    SessionRequestIndexComponent = __decorate([
        core_1.Component({
            selector: 'app-session-request-index',
            templateUrl: './session-request-index.component.html',
            styleUrls: ['./session-request-index.component.css']
        }),
        __metadata("design:paramtypes", [dialog_1.MatDialog, index_1.TutorsService, index_1.CoursesService, index_1.CompanyService, ngx_toastr_1.ToastrService, helpers_1.UtilitiesHelper])
    ], SessionRequestIndexComponent);
    return SessionRequestIndexComponent;
}());
exports.SessionRequestIndexComponent = SessionRequestIndexComponent;
//# sourceMappingURL=session-request-index.component.js.map