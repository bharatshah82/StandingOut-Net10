import { Component, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { TutorsService, CompanyService } from '../../../services';
import { PagedList, TutorTableSearch, PagedTutor, CompanyTutorTableSearch } from '../../../models';

@Component({
    selector: 'tutor-list',
    templateUrl: './tutor-list.html',
})
export class TutorList {
    companyName: string = "";
    companyId: any=null;
    constructor(private companysService: CompanyService,
        @Inject(MAT_DIALOG_DATA) private data: any,
        private dialogRef: MatDialogRef<TutorList>) {
        if (data) { this.companyName = data.name; this.companyId = data.companyId}
    }
    takeValues: any[] = [
        { take: 10, name: 'Show 10' },
        { take: 25, name: 'Show 25' },
        { take: 50, name: 'Show 50' },
        { take: 100, name: 'Show 100' }
    ];
    filterOptions: string[] = ['All', 'ApprovalNotRequired', 'Approved', 'Unapproved']
    searchModel: CompanyTutorTableSearch = {
        take: 10,
        search: '',
        page: 1,
        totalPages: 1,
        sortType: '',
        order: 'ASC',
        filter: '',
        companyId: null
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
    onType(event): void {
        if (event.key === "Enter") {
            this.reloadData();
        }
    };
    getTutors() {
        $('.loading').show();
        this.searchModel.companyId = this.companyId;
        this.companysService.getCompanyTutors(this.searchModel)
            .subscribe(success => {
                this.results = success;
                console.log(this.results);

                $('.loading').hide();
            }, error => {
                console.log(error);
            });
    }
    ngOnInit() {
        this.getTutors();
    };

}