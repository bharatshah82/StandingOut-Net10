import { Component, OnInit } from '@angular/core';
import { TableSearch, PagedList, VoucherCode } from '../../../models/index';
import { VoucherService } from '../../../services/index';
import * as $ from 'jquery';
import { environment } from '../../../../environments/environment';
import { MatDialog } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { VoucherDialogComponent } from '../voucher-dialog/voucher-dialog.component';
declare var title: any;

@Component({
    selector: 'app-voucher-index',
    templateUrl: './voucher-index.component.html'
})

export class VoucherIndexComponent implements OnInit {
    constructor(private voucherService: VoucherService, public dialog: MatDialog, private toastr: ToastrService) { }

    title: string = title;
    takeValues: any[] = [
        { take: 10, name: 'Show 10' },
        { take: 25, name: 'Show 25' },
        { take: 50, name: 'Show 50' },
        { take: 100, name: 'Show 100' }
    ];

    searchModel: TableSearch = {
        take: 10,
        search: '',
        page: 1,
        totalPages: 1,
        sortType: 'Name',
        order: 'ASC',
        filter: '',
    };

    results: PagedList<VoucherCode> = { paged: null, data: null };

    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getVoucher();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getVoucher();
    };

    next(): void {
        this.searchModel.page++;
        this.getVoucher();
    };

    previous(): void {
        this.searchModel.page--;
        this.getVoucher();
    };

    alterOrder(type: string): void {
        this.searchModel.sortType = type;

        if (this.searchModel.order == 'DESC') {
            this.searchModel.order = 'ASC';
        } else {
            this.searchModel.order = 'DESC';
        }

        this.reloadData();
    }

    getVoucher(): void {
        $('.loading').show();

        this.voucherService.getPaged(this.searchModel)
            .subscribe(success => {
                this.results = success;

                if (environment.indexPageAnchoringEnabled == true) {
                    if (environment.smoothScroll == false) {
                        //quick and snappy
                        window.scroll(0, 0);
                    } else {
                        window.scroll({
                            top: 0,
                            left: 0,
                            behavior: 'smooth'
                        });
                    }
                }

                $('.loading').hide();
            }, error => {
                console.log(error);
            });
    };

    ngOnInit() {
        this.getVoucher();
    };

    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };

    //to open popup window add voucher
    voucherModel(id = '') {
        debugger;
        const dialogRef = this.dialog.open(VoucherDialogComponent, {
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

        dialogRef.afterClosed().subscribe((showSnackBar: boolean) => {
            if (showSnackBar) {
                this.getVoucher();
            }
        });
    }
    deleteVoucher(id = '') {
        if (id != '') {
            $('.loading').show();
            this.voucherService.delete(id).subscribe(success => {
                debugger;
                this.toastr.success('Voucher delete successfully!');
                $('.loading').hide();
                this.getVoucher();
            }, error => {
                this.toastr.success('Voucher not deleted!');
                $('.loading').hide();
            });
        }
    }
}

