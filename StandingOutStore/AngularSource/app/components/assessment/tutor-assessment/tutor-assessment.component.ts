import { Component, OnInit } from '@angular/core';
import { ToastrService } from "ngx-toastr";
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { AssessmentSearch, PagedList, AssessmentResult, ConfirmAssessment } from '../../../models/index';
import { AssessmentService } from "../../../services";
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { AssessmentFileModalComponent } from "../assessment-file-modal/assessment-file-modal.component";



declare var title: any;
@Component({
  selector: 'app-tutor-assessment',
  templateUrl: './tutor-assessment.component.html',
  styleUrls: ['./tutor-assessment.component.css']
})
export class TutorAssessmentComponent implements OnInit {
    courseName: string = "";
    docName: string = "";
    courseCode: string = "";
    sName: string = "";
    tName: string = "";
    sharedDate: Date = null;
    completionDate: Date = null;
    constructor(private assessmentService: AssessmentService, private toastr: ToastrService, private sanitizer: DomSanitizer, private modalService: NgbModal) { }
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
        startDate:null,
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
                this.results = response;
                this.results.data.forEach(item => {
                    item.isEdit = item.assessmentStatus === 'Submitted';
                });
            },
            error: (error) => {
                $('.loading').hide();
                console.log(error);
            }
        });
    }
    getFile(item: AssessmentResult, type: string) {
        
        if ((item.assessmentTagId != null || item.assessmentTagId != undefined || item.assessmentTagId != '')
            && (item.fileId != null || item.fileId != undefined || item.fileId != '')) {
            $('.loading').show();
            this.assessmentService.getAssessmentFile(item.assessmentTagId, item.fileId).subscribe({
                next: (response) => {
                    if (response == null || response == undefined) {
                        this.toastr.error('No File Found!');
                    }
                    if (type == "View") {
                        const modalRef = this.modalService.open(AssessmentFileModalComponent, { size: 'lg' });
                        modalRef.componentInstance.fileObj = response;
                        
                        /*modalRef.componentInstance.fileObj.isEdit = item.assessmentStatus == 'Submitted' ? true : false;*/
                        modalRef.componentInstance.fileObj.isEdit = true;
                        modalRef.result.then((result) => {
                        }, (reason) => {
                            console.log('dsmissed - closed no action');
                        });
                    }
                    else if (type == "Download") {
                        this.downloadFile(response);
                    }

                },
                error: (error) => {
                    $('.loading').hide();
                    console.log(error);
                }
            });
        }


    }
    

    downloadFile(fileObj: any): void {
        
        let url = `https://drive.google.com/uc?export=download&id=${fileObj.fileId}`;
        const link = document.createElement('a');
        link.href = url;
        link.target = '_self';
        link.download = fileObj.name || 'download';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        $('.loading').hide();
    }

    confirmAssessment(assessment: AssessmentResult) {
        $('.loading').show();
        
        let confirmAssessment: ConfirmAssessment = {
            assessmentId: assessment.assessmentId,
            grade: assessment.grade,
            mark: Number(assessment.mark),
            isEdit:false
        };
        this.assessmentService.confirmAssessment(confirmAssessment).subscribe({
            next: (response) => {
                $('.loading').hide();
                this.getAssessments();
            },
            error: (error) => {
                $('.loading').hide();
                console.log(error);
            }
        });
    }

    editAssessment(assessment: any): void {
        
        assessment.isEdit = true;

        //$('.loading').show();
        //let confirmAssessment: ConfirmAssessment = {
        //    assessmentId: assessment.assessmentId,
        //    grade: assessment.grade,
        //    mark: Number(assessment.mark),
        //    isEdit: true
        //};
        //this.assessmentService.confirmAssessment(confirmAssessment).subscribe({
        //    next: (response) => {
        //        $('.loading').hide();
        //        this.getAssessments();
        //    },
        //    error: (error) => {
        //        $('.loading').hide();
        //        console.log(error);
        //    }
        //});
        
    }

    saveAssessment(assessment: any): void {
        assessment.isEdit = false;
        this.confirmAssessment(assessment)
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
