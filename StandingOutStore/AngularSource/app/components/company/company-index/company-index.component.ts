import { Component, OnInit, Input } from '@angular/core';
import { CompanyService, CompanySubjectsService, CoursesService, UsersService, subjectImages } from '../../../services';
import { Company, CompanySubject, TeamMeetData, CompanyTableSearch, PagedList,  TableSearch } from '../../../models';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmationDialog } from '../../company-register/company-register/confirmation-dialog.component'
import { ToastrService } from 'ngx-toastr';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { environment } from '../../../../environments/environment';
import { UtilitiesAlertModal } from '../../utilities/utilities-alert-modal/utilities-alert-modal';
import { TutorList } from './tutor-list.component';

declare var isAuthenticated: any;
declare var title: any;

@Component({
    selector: 'app-company-index',
    templateUrl: './company-index.component.html',
})
export class CompanyIndexComponent implements OnInit {

    companies: any;
    alertMessage: any = null;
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
    constructor(private modalService: NgbModal, public dialog: MatDialog, private toastr: ToastrService, private companysService: CompanyService) {}

    getCompanies() {
        $('.loading').show();
        this.companysService.getCompanys(this.searchModel)
            .subscribe(success => {
                this.companies = success;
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
            });
    }
    ngOnInit(): void {
        this.getCompanies();
    }

    results: PagedList<any> = { paged: null, data: null };

    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getCompanies();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getCompanies();
    };

    next(): void {
        this.searchModel.page++;
        this.getCompanies();
    };

    previous(): void {
        this.searchModel.page--;
        this.getCompanies();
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
    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };

    approveProfileConfirm(companyId): void {
        const modalRef = this.modalService.open(UtilitiesAlertModal, { size: 'md' });

        //set any variables
        modalRef.componentInstance.confirmButtons = true;
        modalRef.componentInstance.title = 'Approve Profile Confirmation';
        modalRef.componentInstance.message = 'Are you sure you want to approve this Profile, this cannot be undone.';
        modalRef.componentInstance.noButtonText = 'No';
        modalRef.componentInstance.yesButtonText = 'Yes';
        modalRef.componentInstance.yesButtonClass = "btn btn-danger mr-7";
        modalRef.componentInstance.noButtonClass = "btn btn-primary mr-7";

        //handle the response

        modalRef.result.then((result) => {
            if (result == true) {
                this.approveProfileConfirmed(companyId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    rejectProfileConfirm(companyId): void {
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
                this.rejectProfileConfirmed(companyId);
            }
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    approveProfileConfirmed(companyId): void {
        $('.loading').show();

        this.companysService.approveProfile(companyId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Company profile approve successfully');
        }, err => {
            this.toastr.error('We were unable to approve the company profile');
        });
    };

    rejectProfileConfirmed(companyId): void {
        $('.loading').show();

        this.companysService.rejectProfile(companyId).subscribe(success => {
            this.ngOnInit();
            this.toastr.success('Company profile rejected successfully');
        }, err => {
            this.toastr.error('We were unable to reject the company profile');
        });
    };

    viewProfile(companyId) {
        debugger;
        //window.location.href = window.location.origin + "/company/" + companyId;
        window.open(window.location.origin + '/company/' + companyId, '_blank');
    }

    //Company Tuotrs
    showTutors(companyId,name) {
        const dialogRef = this.dialog.open(TutorList, {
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
    }
}
