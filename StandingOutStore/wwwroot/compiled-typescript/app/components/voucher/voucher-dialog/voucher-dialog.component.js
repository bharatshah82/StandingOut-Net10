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
exports.VoucherDialogComponent = void 0;
var core_1 = require("@angular/core");
var dialog_1 = require("@angular/material/dialog");
var forms_1 = require("@angular/forms");
var ngx_toastr_1 = require("ngx-toastr");
var index_1 = require("../../../services/index");
var common_1 = require("@angular/common");
var VoucherDialogComponent = /** @class */ (function () {
    function VoucherDialogComponent(dialogRef, data, fb, toastr, voucherService, datepipe) {
        this.dialogRef = dialogRef;
        this.data = data;
        this.fb = fb;
        this.toastr = toastr;
        this.voucherService = voucherService;
        this.datepipe = datepipe;
        this.usedCount = 0;
        this.isUpdate = false;
        this.CreateVoucherSubmitted = false;
        debugger;
        this.voucherId = data.id != '' ? data.id : null;
    }
    Object.defineProperty(VoucherDialogComponent.prototype, "CreateVoucherControls", {
        get: function () { return this.CreateVoucher.controls; },
        enumerable: false,
        configurable: true
    });
    ;
    VoucherDialogComponent.prototype.formatDate = function (date) {
        var d = new Date(date), month = '' + (d.getMonth() + 1), day = '' + d.getDate(), year = d.getFullYear();
        if (month.length < 2)
            month = '0' + month;
        if (day.length < 2)
            day = '0' + day;
        return [year, month, day].join('-');
    };
    VoucherDialogComponent.prototype.ngOnInit = function () {
        var _this = this;
        this.minDate = this.formatDate(new Date());
        this.CreateVoucher = this.fb.group({
            voucherCodeId: [null],
            voucherCodeValue: ['', [forms_1.Validators.required]],
            percentageDiscount: ['', [forms_1.Validators.required, forms_1.Validators.pattern(/^-?(0|[1-9]\d*)?$/)]],
            startDate: ['', [forms_1.Validators.required]],
            endDate: ['', [forms_1.Validators.required]],
        });
        if (this.voucherId != null) {
            this.isUpdate = true;
            $('.loading').show();
            this.voucherService.getById(this.voucherId).subscribe(function (success) {
                debugger;
                _this.voucherData = success;
                _this.usedCount = success.usedCount;
                _this.CreateVoucher.patchValue({
                    voucherCodeValue: success.voucherCodeValue,
                    percentageDiscount: success.percentageDiscount,
                    startDate: _this.datepipe.transform(success.startDate, 'yyyy-MM-dd'),
                    endDate: _this.datepipe.transform(success.endDate, 'yyyy-MM-dd'),
                });
                $('.loading').hide();
            }, function (error) {
                $('.loading').hide();
            });
        }
    };
    VoucherDialogComponent.prototype.closeDialog = function () {
        this.dialogRef.close(true);
    };
    //submit form
    VoucherDialogComponent.prototype.submitCreateVoucherForm = function () {
        var _this = this;
        this.CreateVoucherSubmitted = true;
        if (!this.CreateVoucher.valid) {
            return false;
        }
        debugger;
        var voucherData = this.CreateVoucher.getRawValue();
        if (parseFloat(parseFloat(voucherData.percentageDiscount).toFixed(2)) > 50.00 && parseFloat(parseFloat(voucherData.percentageDiscount).toFixed(2)) < 100.00) {
            this.toastr.warning('Discount up to 50% only!');
            return false;
        }
        if (new Date(voucherData.endDate).getDate() < new Date(voucherData.startDate).getDate()) {
            this.toastr.warning('Voucher end date should be greater then the start date!');
            return false;
        }
        else if (new Date(voucherData.startDate).getDate() < new Date().getDate()) {
            this.toastr.warning('Voucher start date should be greater then the current date!');
            return false;
        }
        debugger;
        if (parseFloat(parseFloat(voucherData.percentageDiscount).toFixed(2)) < 0.00 || parseFloat(parseFloat(voucherData.percentageDiscount).toFixed(2)) > 100.00) {
            this.toastr.warning('Discount between 1% to 100%');
            return false;
        }
        if (this.voucherId != null) {
            voucherData.voucherCodeId = this.voucherId;
        }
        $('.loading').show();
        this.voucherService.createOrUpdate(voucherData).subscribe(function (success) {
            debugger;
            if (_this.voucherId != null) {
                _this.toastr.success('Voucher update successfully!');
            }
            else {
                _this.toastr.success('Voucher created successfully!');
            }
            $('.loading').hide();
            _this.closeDialog();
        }, function (error) {
            $('.loading').hide();
        });
    };
    VoucherDialogComponent = __decorate([
        core_1.Component({
            selector: 'app-voucher-dialog',
            templateUrl: './voucher-dialog.component.html',
            styleUrls: ['./voucher-dialog.component.css'],
            encapsulation: core_1.ViewEncapsulation.None,
            providers: [common_1.DatePipe]
        }),
        __param(1, core_1.Inject(dialog_1.MAT_DIALOG_DATA)),
        __metadata("design:paramtypes", [dialog_1.MatDialogRef, Object, forms_1.FormBuilder, ngx_toastr_1.ToastrService, index_1.VoucherService, common_1.DatePipe])
    ], VoucherDialogComponent);
    return VoucherDialogComponent;
}());
exports.VoucherDialogComponent = VoucherDialogComponent;
//# sourceMappingURL=voucher-dialog.component.js.map