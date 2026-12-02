import { Component, OnInit } from '@angular/core';
import { AssessmentSearch, PagedList, AssessmentResult } from '../../../models/index';
import { AssessmentService } from "../../../services";
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';



declare var title: any;

@Component({
  selector: 'app-company-assessment',
  templateUrl: './company-assessment.component.html',
  styleUrls: ['./company-assessment.component.css']
})
export class CompanyAssessmentComponent implements OnInit {
    courseName: string = "";
    docName: string = "";
    courseCode: string = "";
    sName: string = "";
    tName: string = "";
    sharedDate: Date = null;
    completionDate: Date = null;

    assessmentResult: AssessmentResult[] = [];
    constructor(private assessmentService: AssessmentService, private modalService: NgbModal) { }


    ngOnInit(): void {
        this.getAssessments();
    }
    area: string = "Admin";
    takeValues: any[] = [
        { take: 10, name: 'Show 10' },
        { take: 25, name: 'Show 25' },
        { take: 50, name: 'Show 50' },
        { take: 100, name: 'Show 100' }
    ];

    searchModel: AssessmentSearch = {

        courseName: '',
        sessionName: '',
        studyLevelName: '',
        tutorName: '',
        studentName: '',
        assessmentStatus: '',

        take: 10,
        startDate: null,
        page: 1,
        totalPages: 1,
        sortType: 'StartDate',
        order: 'DESC',
        filter: '',
    };
    results: PagedList<AssessmentResult> = { paged: null, data: null };
    updateSearchModel(type: string): void {
        if (type === 'rows') {
            this.searchModel.page = 1;
        }

        this.getAssessments();
    };

    reloadData(): void {
        this.searchModel.page = 1;
        this.getAssessments();
    };

    next(): void {
        this.searchModel.page++;
        this.getAssessments();
    };

    previous(): void {
        this.searchModel.page--;
        this.getAssessments();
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
    getAssessments() {
        $('.loading').show();
        console.log(this.searchModel)
        this.assessmentService.getAssessments(this.searchModel).subscribe({
            next: (response) => {
                $('.loading').hide();
                debugger;
                this.results = response;
            },
            error: (error) => {
                $('.loading').hide();
                console.log(error);
            }
        });
    }


    showAssessmentInfoBox(templateRef, assessment: AssessmentResult) {
        this.courseName = assessment.courseName;
        this.docName = assessment.assessmentName;
        this.courseCode = assessment.courseCode;
        this.sName = assessment.studentName;
        this.tName = assessment.tutorName;
        this.sharedDate = assessment.sharedDate;
        this.completionDate = assessment.completionDate;


        const modalRef = this.modalService.open(templateRef, {
            size: 'md',
            windowClass: 'left-center-modal'
        });

        modalRef.result.then((result) => {
        }, (reason) => {
            console.log('dismissed - closed no action');
        });
    }

}
