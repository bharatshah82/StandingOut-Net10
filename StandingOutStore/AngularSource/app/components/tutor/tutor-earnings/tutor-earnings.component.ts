import { Component, OnInit } from '@angular/core';
import { TableSearch, PagedList, ClassSession, WeeklyBillingSummary } from '../../../models/index';
import { ClassSessionsService, UsersService, StripeService } from '../../../services/index';
import * as $ from 'jquery';
import { environment } from '../../../../environments/environment';
import { ToastrService } from 'ngx-toastr';
import { UtilitiesHelper } from '../../../helpers';

declare let area: string;
declare var stripeCountry: any;
declare var alertMessage: any;

@Component({
    selector: 'app-tutor-earnings',
  templateUrl: './tutor-earnings.component.html',
    styleUrls: ['./tutor-earnings.component.css']
})
export class TutorEarningsComponent implements OnInit {
    tabList: string[] = ['Earnings', 'Minutes used','Payments & Receipts'];
    selectedTab = this.tabList[0];
    colspan: number = 9;
    alertMessage: any = alertMessage;
    showReloadList: boolean = false;
    stripeCountry: any = stripeCountry;
    //toLoad: number = this.stripeConnectAccountId !== undefined && this.stripeConnectAccountId != null && this.stripeConnectAccountId != '' && (success == true || success === undefined) ? 1 : 0;
    //loaded: number = 0;

    constructor(private classSessionsService: ClassSessionsService, private usersService: UsersService, private stripeService: StripeService, private toastr: ToastrService, private utilities: UtilitiesHelper) {
        if (this.area == 'Admin')
            this.colspan = 11;

    }
    area: string = area;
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
        sortType: 'StartDate',
        order: 'DESC',
        filter: '',
    };

    results: PagedList<ClassSession> = { paged: null, data: null };
    weeklyBillingResult: PagedList<WeeklyBillingSummary> = { paged: null, data: null };
    earningTotals = { participants: 0, studentFee: 0, minuteUsed: 0, costs: 0,tutoringFee: 0, tutorEarning: 0 }
    weeklyTotals = {numberOfSession: 0, numberOfAttendees: 0, minuteUsed: 0, costs: 0 };

    changeTab(index: number) {
        alert();
        this.selectedTab = this.tabList[index];
    }

    onTabChange(tab: string, index: number): void {
        this.selectedTab = tab;
        if (tab === 'Payments & Receipts' && index==2) {
            this.getWeeklyBillingSummary();
        }
    }



    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getClassSessions();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getClassSessions();
    };

    next(): void {
        this.searchModel.page++;
        this.getClassSessions();
    };

    previous(): void {
        this.searchModel.page--;
        this.getClassSessions();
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

    getClassSessions(): void {
        debugger;
        $('.loading').show();
        this.classSessionsService.getEarnings(this.searchModel)
            .subscribe(success => {
                this.results = success;
                this.calculateEarningTotals();
                debugger;
                for (let i = 0; i < this.results.data.length; i++) {
                    if (this.results.data[i]) {
                        this.results.data[i].startDate = this.utilities.getStartTimeDate(this.results.data[i].startDate);
                        this.results.data[i].endDate = this.utilities.getStartTimeDate(this.results.data[i].endDate);
                    }
                }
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
                $('.loading').hide();
            });
        this.classSessionsService.getWeeklyBillingSummary(this.searchModel)
            .subscribe(success => {
                debugger;
                this.weeklyBillingResult = success;
                console.log(this.weeklyBillingResult)
               
                $('.loading').hide();
            }, error => {
                console.log(error);
            });
    };
    getWeeklyBillingSummary(): void {
        debugger;
        $('.loading').show();
        this.classSessionsService.getWeeklyBillingSummary(this.searchModel)
            .subscribe(success => {
                debugger;
                this.weeklyBillingResult = success;
                console.log(this.weeklyBillingResult)
                this.calculateWeeklyTotals();
                $('.loading').hide();
            }, error => {
                console.log(error);
                $('.loading').show();
            });
    };


    ngOnInit() {
        this.getClassSessions();
        this.getUserAlertMessage();
    };

    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };

    getTotalEarnings(): number {
        var result = 0;

        if (this.results.data != null) {
            for (var i = 0; i < this.results.data.length; i++) {
                result += this.results.data[i].vendorEarningAmount;
            }
        }

        return result;
    };
    getTotalBillableAmount(): number {
        return this.results.data.reduce(
            (total, item) => total + (item.totalBillableAmount || 0),
            0
        );
    }
    calculateEarningTotals(): void {
        this.earningTotals = this.results.data.reduce(
            (total, item) => {
                total.participants += item.attendeesCount || 0;
                total.studentFee += item.studentFees || 0;
                total.minuteUsed += item.totalBillableMinutes || 0;
                total.costs += item.totalBillableAmount || 0;
                total.tutoringFee += item.standingOutFees || 0;
                total.tutorEarning += item.vendorEarningAmount || 0;

                return total;
            },
            {
                participants: 0,
                studentFee: 0,
                minuteUsed:0,
                costs: 0,
                tutoringFee: 0,
                tutorEarning: 0,
            }
        );
    }
    
    calculateWeeklyTotals(): void {
        this.weeklyTotals = this.weeklyBillingResult.data.reduce(
            (total, item) => {
                total.numberOfSession += item.numberOfSession || 0;
                total.numberOfAttendees += item.numberOfAttendees || 0;
                total.minuteUsed += item.minuteUsed || 0;
                total.costs += item.costs || 0;

                return total;
            },
            {
                numberOfSession: 0,
                numberOfAttendees: 0,
                minuteUsed: 0,
                costs: 0
            }
        );
    }

    getUserAlertMessage() {
        this.usersService.userAlert()
            .subscribe(success => {
                this.alertMessage = success;
            }, error => {
            });
    }
}

