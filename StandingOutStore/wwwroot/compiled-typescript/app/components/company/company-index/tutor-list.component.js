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
var __param = (this && this.__param) || function (paramIndex, decorator) {
    return function (target, key) { decorator(target, key, paramIndex); }
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.TutorList = void 0;
var core_1 = require("@angular/core");
var dialog_1 = require("@angular/material/dialog");
var services_1 = require("../../../services");
var TutorList = /** @class */ (function () {
    function TutorList(companysService, data, dialogRef) {
        this.companysService = companysService;
        this.data = data;
        this.dialogRef = dialogRef;
        this.companyName = "";
        this.companyId = null;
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
            sortType: '',
            order: 'ASC',
            filter: '',
            companyId: null
        };
        this.results = { paged: null, data: null };
        if (data) {
            this.companyName = data.name;
            this.companyId = data.companyId;
        }
    }
    TutorList.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getTutors();
    };
    ;
    TutorList.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getTutors();
    };
    ;
    TutorList.prototype.next = function () {
        this.searchModel.page++;
        this.getTutors();
    };
    ;
    TutorList.prototype.previous = function () {
        this.searchModel.page--;
        this.getTutors();
    };
    ;
    TutorList.prototype.onType = function (event) {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    ;
    TutorList.prototype.getTutors = function () {
        var _this = this;
        $('.loading').show();
        this.searchModel.companyId = this.companyId;
        this.companysService.getCompanyTutors(this.searchModel)
            .subscribe(function (success) {
            _this.results = success;
            console.log(_this.results);
            $('.loading').hide();
        }, function (error) {
            console.log(error);
        });
    };
    TutorList.prototype.ngOnInit = function () {
        this.getTutors();
    };
    ;
    TutorList = __decorate([
        core_1.Component({
            selector: 'tutor-list',
            templateUrl: './tutor-list.html',
        }),
        __param(1, core_1.Inject(dialog_1.MAT_DIALOG_DATA)),
        __metadata("design:paramtypes", [services_1.CompanyService, Object, dialog_1.MatDialogRef])
    ], TutorList);
    return TutorList;
}());
exports.TutorList = TutorList;
//# sourceMappingURL=tutor-list.component.js.map