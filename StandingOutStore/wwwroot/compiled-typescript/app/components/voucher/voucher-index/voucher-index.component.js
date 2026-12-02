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
exports.VoucherIndexComponent = void 0;
var core_1 = require("@angular/core");
var index_1 = require("../../../services/index");
var $ = require("jquery");
var environment_1 = require("../../../../environments/environment");
var dialog_1 = require("@angular/material/dialog");
var ngx_toastr_1 = require("ngx-toastr");
var voucher_dialog_component_1 = require("../voucher-dialog/voucher-dialog.component");
var VoucherIndexComponent = /** @class */ (function () {
    function VoucherIndexComponent(voucherService, dialog, toastr) {
        this.voucherService = voucherService;
        this.dialog = dialog;
        this.toastr = toastr;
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
    VoucherIndexComponent.prototype.updateSearchModel = function (type) {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }
        this.getVoucher();
    };
    ;
    VoucherIndexComponent.prototype.reloadData = function () {
        this.searchModel.page = 1;
        this.getVoucher();
    };
    ;
    VoucherIndexComponent.prototype.next = function () {
        this.searchModel.page++;
        this.getVoucher();
    };
    ;
    VoucherIndexComponent.prototype.previous = function () {
        this.searchModel.page--;
        this.getVoucher();
    };
    ;
    VoucherIndexComponent.prototype.alterOrder = function (type) {
        this.searchModel.sortType = type;
        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        }
        else {
            this.searchModel.order = 'DESC';
        }
        this.reloadData();
    };
    VoucherIndexComponent.prototype.getVoucher = function () {
        var _this = this;
        $('.loading').show();
        this.voucherService.getPaged(this.searchModel)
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
    VoucherIndexComponent.prototype.ngOnInit = function () {
        this.getVoucher();
    };
    ;
    VoucherIndexComponent.prototype.onType = function (event) {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    ;
    //to open popup window add voucher
    VoucherIndexComponent.prototype.voucherModel = function (id) {
        var _this = this;
        if (id === void 0) { id = ''; }
        debugger;
        var dialogRef = this.dialog.open(voucher_dialog_component_1.VoucherDialogComponent, {
            //maxWidth: '60vw',
            maxWidth: '40vw',
            //width: '100%',
            //height: '72%',
            panelClass: 'myClass',
            autoFocus: false,
            data: {
                'id': id
            }
        });
        dialogRef.afterClosed().subscribe(function (showSnackBar) {
            if (showSnackBar) {
                _this.getVoucher();
            }
        });
    };
    VoucherIndexComponent.prototype.deleteVoucher = function (id) {
        var _this = this;
        if (id === void 0) { id = ''; }
        if (id != '') {
            $('.loading').show();
            this.voucherService.delete(id).subscribe(function (success) {
                debugger;
                _this.toastr.success('Voucher delete successfully!');
                $('.loading').hide();
                _this.getVoucher();
            }, function (error) {
                _this.toastr.success('Voucher not deleted!');
                $('.loading').hide();
            });
        }
    };
    VoucherIndexComponent = __decorate([
        core_1.Component({
            selector: 'app-voucher-index',
            templateUrl: './voucher-index.component.html'
        }),
        __metadata("design:paramtypes", [index_1.VoucherService, dialog_1.MatDialog, ngx_toastr_1.ToastrService])
    ], VoucherIndexComponent);
    return VoucherIndexComponent;
}());
exports.VoucherIndexComponent = VoucherIndexComponent;
//# sourceMappingURL=voucher-index.component.js.map