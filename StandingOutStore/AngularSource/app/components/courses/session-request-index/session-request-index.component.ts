import { Component, OnInit, ViewChild, Input, Output, EventEmitter } from '@angular/core';
import { TableSearch, PagedList, SessionRequestList } from '../../../models/index';
import { CoursesService, TutorsService, CompanyService } from '../../../services/index';
import { CalenderSchedulerComponent } from '../../calender-scheduler/calender-scheduler.component';
import * as $ from 'jquery';
import { ToastrService } from 'ngx-toastr';
import { MatDialog } from '@angular/material/dialog';
import { UtilitiesHelper } from '../../../helpers';
import Swal from 'sweetalert2';

declare var alertMessage: any;
declare var stripeCountry: any;

@Component({
    selector: 'app-session-request-index',
    templateUrl: './session-request-index.component.html',
    styleUrls: ['./session-request-index.component.css']
})
export class SessionRequestIndexComponent implements OnInit {

    @Output() changeTab = new EventEmitter<number>();
    @Input() filter: string;
    @Input() isCompany: boolean;
    stripeCountry: any = stripeCountry;
    alertMessage: any = alertMessage;
    selectedTutorsData: any = [];
    isBookedSlotVisible: boolean = true;
    fromSettingPage: boolean = false;
    editSlot: boolean = false;
    showCalender: boolean= false;
    @ViewChild('calendarRef', { static: false }) calendarRef: CalenderSchedulerComponent;

    constructor(public dialog: MatDialog, private tutorsService: TutorsService, private coursesService: CoursesService, private companyService: CompanyService, private toastr: ToastrService, private utilities: UtilitiesHelper) { }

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

    results: PagedList<SessionRequestList> = { paged: null, data: null };
    canActionTaken: boolean = true;


    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getSessionRequest();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getSessionRequest();
    };

    next(): void {
        this.searchModel.page++;
        this.getSessionRequest();
    };

    previous(): void {
        this.searchModel.page--;
        this.getSessionRequest();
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
    getSessionRequest(): void {
        $('.loading').show();
        this.coursesService.getSessionRequest(this.searchModel)
            .subscribe(success => {
                debugger
                this.results = success;
                //for (let i = 0; i < success.data.length; i++) {
                //    if (success.data[i]) {
                //        this.results.data[i].price = 0;
                //    }
                //}
                $('.loading').hide();
            }, error => {
                console.log(error);
            });
    };

    getTutorAvailability(tutorId) {
        debugger;
        $('.loading').show();
        this.companyService.getTutorAvailabilities(tutorId)
            .subscribe(success => {
                if (success != null) {
                    this.selectedTutorsData = success;
                    this.showCalender = true;
                    $('.loading').hide();
                }
            }, error => {
            });
    }
    
    ngOnInit() {
        this.searchModel.order = this.filter == 'upcoming' ? 'ASC' : 'DESC';
        this.searchModel.filter = this.filter;
       /* this.canActionTaken = this.actionTaken;*/
        this.getSessionRequest();
    };

    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    onGetInfo(item: SessionRequestList) {
        console.log(item);
        Swal.fire({
            html: `
                   <div  style="text-align: left;">
                       <h3>Request User Info</h3>
                       <p style="color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;">
                           <span style="font-weight:700;">Name:</span> ${item.requestUserName}
                       </p>
                       <p style="color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;">
                           <span style="font-weight:700;">Email:</span>${item.requestUserEmail}
                       </p>
                       <p style="color:#485465; font-size:14px; font-family:Manrope, sans-serif; line-height:21px; margin:0 0 8px 0;">
                           <span style="font-weight:700;">Contact No:</span> ${item.requestUserContactNo}
                       </p>
                   </div>
                  `,
            
            width: '300px',
            padding: '10px',
            //position: "top-end",
            //showCancelButton: true,
            //cancelButtonText: "Ok",
            //cancelButtonColor: "#3085d6"
        });
    }
    onShowCalender(item: SessionRequestList) {
        this.getTutorAvailability(item.tutorId);
    }

    onCourseCreate(item: SessionRequestList): void {
        debugger;
        if (!item.sessionRequestId || item.pricePerPerson == null || item.pricePerPerson < 0) {
            this.toastr.error('Enter a valid lesson price.');
            return;
        }

        Swal.fire({
            title: "Confirm Lesson Price",
            html: `
                                    <div style="text-align: left; line-height: 1.6;">
                                        <p>Please check the lesson price before continuing.</p>

                                        <p>
                                            <strong>If you are taking payment externally?</strong><br>
                                            Click <strong>Edit Price</strong> and set the lesson price to <strong>${stripeCountry.currencySymbol}0</strong>.
                                        </p>

                                        <p>
                                            <strong>If you are taking payment through 2utoring?</strong><br>
                                            Check that the displayed price is correct. If it is, click
                                            <strong>Continue</strong>. If you need to change it, click
                                            <strong>Edit Price</strong>.
                                        </p>
                                    </div>
                                `,
            icon: "info",
            position: "top-end",
            showCancelButton: true,
            confirmButtonText: "Edit Price",
            cancelButtonText: "Continue",
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33"
        }).then((result) => {
            if (result.isConfirmed) {
                debugger;
                setTimeout(() => {
                    const input = document.getElementById(item.sessionRequestId);

                    if (input) {
                        (input as HTMLInputElement).focus();
                        (input as HTMLInputElement).select();
                    }
                }, 400);
            }
            else {
                const request = { sessionRequestId: item.sessionRequestId, pricePerPerson: item.pricePerPerson };
                $('#create-course-loding').show();
                this.coursesService.createCourseFromSessionRequest(request).subscribe(
                    response => {
                        debugger;
                        $('#create-course-loding').hide();
                        if (response.length==0) {
                            this.toastr.success('Course created successfully.');
                            this.getSessionRequest();
                            this.changeTab.emit(1);
                        }
                        else {
                            this.toastr.error(response[0]);
                        }
                        },
                        error => {
                            $('#create-course-loding').hide();
                        });
            }
        });



       
    }
    onRequestDelete(item: SessionRequestList): void {
        debugger;
        if (!item.sessionRequestId) {
            this.toastr.error('Session request id is required.');
            return;
        }
        this.coursesService
            .deleteSessionRequest(item.sessionRequestId)
            .subscribe(
                response => {
                    $('.loading').hide();
                    this.toastr.success('Session request deleted successfully.');
                    this.getSessionRequest();
                },
                error => {
                    $('.loading').hide();
                });
    }

}
