import { Component, OnInit, ViewChild } from '@angular/core';
import { TableSearch, PagedList, PagedTutor, TutorTableSearch } from '../../../models/index';
import { TutorsService, UsersService } from '../../../services/index';
import * as $ from 'jquery';
import { environment } from '../../../../environments/environment';
import { MatDialog } from '@angular/material/dialog';
import { TutorInviteModalComponent } from '../tutor-invite-modal/tutor-invite-modal';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { ToastrService } from 'ngx-toastr';
import { TutorInfoDialogComponent } from '../tutors-index/tutor-info-dialog.component';
import { TutorProfileViewComponent } from '../tutor-profile-view/tutor-profile-view.component';
import { UtilitiesAlertModal } from '../../utilities/utilities-alert-modal/utilities-alert-modal';



declare var title: any;

@Component({
    selector: 'app-tutor-status',
    templateUrl: './tutor-status.component.html'
})

export class TutorStatusComponent implements OnInit {
    constructor(private modalService: NgbModal, public dialog: MatDialog, private tutorsService: TutorsService, private toastr: ToastrService, private usersService: UsersService) { }
    alertMessage: any = null;
    title: string = title;
    //title: string = 'Tutor Managements';
    takeValues: any[] = [
        { take: 10, name: 'Show 10' },
        { take: 25, name: 'Show 25' },
        { take: 50, name: 'Show 50' },
        { take: 100, name: 'Show 100' }
    ];

    filterOptions: string[] = ['All', 'ApprovalNotRequired', 'Approved', 'Unapproved']

    searchModel: TutorTableSearch = {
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

    results: PagedList<PagedTutor> = { paged: null, data: null };

    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getTutors();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getTutors();
    };

    next(): void {
        this.searchModel.page++;
        this.getTutors();
    };

    previous(): void {
        this.searchModel.page--;
        this.getTutors();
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

    getTutors(): void {
        debugger;
        $('.loading').show();

        this.tutorsService.getPaged(this.searchModel)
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
        this.getTutors();
    };

    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };

    approveProfileConfirm(tutorId): void {
        const modalRef = this.modalService.open(UtilitiesAlertModal, { size: 'md' });

        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7 custom-btn-width";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7 custom-btn-width";

        //handle the response

        modalRef.result.then((result) => {
            if (result == true) {
                this.approveProfileConfirmed(tutorId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    rejectProfileConfirm(tutorId): void {
        const modalRef = this.modalService.open(UtilitiesAlertModal, { size: 'md' });

        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Reject Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to reject this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";

        //handle the response

        modalRef.result.then((result) => {
            if (result == true) {
                this.rejectProfileConfirmed(tutorId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    approveDBSConfirm(tutorId): void {
        const modalRef = this.modalService.open(UtilitiesAlertModal, { size: 'md' });

        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve DBS Certificate Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this DBS Certificate, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";

        //handle the response

        modalRef.result.then((result) => {
            if (result == true) {
                this.approveDBSConfirmed(tutorId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    rejectDBSConfirm(tutorId): void {
        const modalRef = this.modalService.open(UtilitiesAlertModal, { size: 'md' });

        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Reject DBS Certificate Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to reject this DBS Certificate, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";

        //handle the response

        modalRef.result.then((result) => {
            if (result == true) {
                this.rejectDBSConfirmed(tutorId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    approveProfileConfirmed(tutorId): void {
        $('.loading').show();

        this.tutorsService.approveProfile(tutorId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Tutor profile approve successfully');
        }, err => {
            this.toastr.error('We were unable to approve the tutor profile');
        });
    };

    rejectProfileConfirmed(tutorId): void {
        $('.loading').show();

        this.tutorsService.rejectProfile(tutorId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Tutor profile rejected successfully');
        }, err => {
            this.toastr.error('We were unable to reject the tutor profile');
        });
    };

    approveDBSConfirmed(tutorId): void {
        this.tutorsService.approveDBS(tutorId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Background check approved successfully');
        }, err => {
            this.toastr.error('We were unable to approve the background check');
        });
    };

    rejectDBSConfirmed(tutorId): void {
        this.tutorsService.rejectDBS(tutorId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Background check rejected successfully');
        }, err => {
            this.toastr.error('We were unable to reject the background check');
        });
    };

    viewProfile(tutorId) {
        window.location.href = window.location.origin + "/tutor/" + tutorId;
    }
}

