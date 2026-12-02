import { Component, OnInit, Input, Inject, ViewEncapsulation } from '@angular/core';
import { MatDialog, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';

import { FormGroup, Validators, FormBuilder } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { VoucherService } from '../../../services/index';
import { VoucherCode } from '../../../models';
import { DatePipe } from '@angular/common'



@Component({
    selector: 'app-voucher-dialog',
    templateUrl: './voucher-dialog.component.html',
    styleUrls: ['./voucher-dialog.component.css'],
    encapsulation: ViewEncapsulation.None,
    providers: [DatePipe]
})
export class VoucherDialogComponent {
    minDate: string;
    usedCount: number=0;
    voucherId: null;
    isUpdate: boolean = false;
    voucherData: VoucherCode;
    CreateVoucher: FormGroup;
    CreateVoucherSubmitted: boolean = false;
    get CreateVoucherControls() { return this.CreateVoucher.controls };
    constructor(public dialogRef: MatDialogRef<VoucherDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data, private fb: FormBuilder, private toastr: ToastrService, private voucherService: VoucherService, public datepipe: DatePipe) {
        debugger;
        this.voucherId = data.id != '' ? data.id : null;
    }

     formatDate(date) {
    var d = new Date(date),
        month = '' + (d.getMonth() + 1),
        day = '' + d.getDate(),
        year = d.getFullYear();

    if (month.length < 2)
        month = '0' + month;
    if (day.length < 2)
        day = '0' + day;

    return [year, month, day].join('-');
}
    ngOnInit() {
        

        this.minDate = this.formatDate(new Date());
        this.CreateVoucher = this.fb.group({
            voucherCodeId:[null],
            voucherCodeValue: ['', [Validators.required]],
            percentageDiscount: ['', [Validators.required, Validators.pattern(/^-?(0|[1-9]\d*)?$/)]],
            startDate: ['', [Validators.required]],
            endDate: ['', [Validators.required]],
        });
        if (this.voucherId != null) {
            this.isUpdate = true;
            $('.loading').show()
            this.voucherService.getById(this.voucherId).subscribe(success => {
                debugger;
                this.voucherData = success
                this.usedCount = success.usedCount;
                this.CreateVoucher.patchValue({
                    voucherCodeValue: success.voucherCodeValue,
                    percentageDiscount: success.percentageDiscount,
                    startDate: this.datepipe.transform(success.startDate, 'yyyy-MM-dd'),
                    endDate: this.datepipe.transform(success.endDate, 'yyyy-MM-dd'),
                });

                $('.loading').hide();

            }, error => {
                $('.loading').hide();
            });
        }
        
    }

        closeDialog() {
            this.dialogRef.close(true);
        }

        //submit form
        submitCreateVoucherForm() {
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
            } else if (new Date(voucherData.startDate).getDate() < new Date().getDate()) {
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
            this.voucherService.createOrUpdate(voucherData).subscribe(success => {
                debugger;
                if (this.voucherId != null) {
                    this.toastr.success('Voucher update successfully!');
                }
                else {
                    this.toastr.success('Voucher created successfully!');
                }
                
                
                $('.loading').hide();
                this.closeDialog()
            }, error => {
                $('.loading').hide();
            });
        }
    }




