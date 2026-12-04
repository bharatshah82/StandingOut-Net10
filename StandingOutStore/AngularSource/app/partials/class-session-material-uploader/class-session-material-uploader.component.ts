import { Component, EventEmitter, Output, Input, OnInit, SimpleChanges } from "@angular/core";
import { SessionDocumentsService, AssessmentService } from "../../services";
import { SessionDocument, AssessmentTag } from "../../models";
import { FileUploader, ParsedResponseHeaders } from "ng2-file-upload";
import { ServiceHelper } from "../../helpers";
import { ToastrService } from "ngx-toastr";
import { NgbModal } from "@ng-bootstrap/ng-bootstrap";
import { DocumentPermissionModalComponent } from "../../components/documents/document-permission-modal/document-permission-modal.component";
import { DocumentAssessmentModalComponent } from "../../components/documents/document-assessment-modal/document-assessment-modal.component";
import { HttpClient } from '@angular/common/http';
import { forkJoin } from 'rxjs';

@Component({
    selector: 'app-class-session-material-uploader',
    templateUrl: './class-session-material-uploader.component.html',
    styleUrls: ['./class-session-material-uploader.component.scss']
})

export class ClassSessionMaterialUploaderComponent implements OnInit {
    constructor(private sessionDocumentsService: SessionDocumentsService, private assessmentService: AssessmentService, private toastr: ToastrService, private modalService: NgbModal, private http: HttpClient) { }

    serviceHelper: ServiceHelper = new ServiceHelper();

    @Input() isOne2One: false;
    @Input() titleInput: string;
    @Input() subtitleInput: string;
    @Input() iconImg: string;
    @Input() type: string='';
    @Input() classSessionId: string = '';
    @Input() tutorName: string;
    @Input() tutorUserId: string = '';
    @Input() sessionStartDate: string = '';
    

    @Output() emitLoaded = new EventEmitter<boolean>();

    sessionDocuments: SessionDocument[] = [];
    assessmentTag: AssessmentTag[] = [];
    public uploader: FileUploader = new FileUploader({autoUpload: false,removeAfterUpload: false,queueLimit: 50});
    //public uploader: FileUploader = new FileUploader({ url: this.serviceHelper.baseApi + `/api/sessionDocuments/${this.type}/upload/` + this.classSessionId, method: 'POST' });
    
    public dropZoneOver: boolean = false;
    uploaderShow: boolean = true;

    ngOnInit(): void {
        
        this.uploader.options.url =
            this.serviceHelper.baseApi +
            `/api/sessionDocuments/${this.type}/upload/` +
            this.classSessionId;

        forkJoin({
            files: this.sessionDocumentsService.getFiles(this.classSessionId, this.type),
            tags: this.assessmentService.getAssessmentTag(this.classSessionId, this.type)
        }).subscribe({
            next: (response) => {

                this.sessionDocuments = response.files;
                this.assessmentTag = response.tags;

                this.sessionDocuments.forEach(sessionDocument => {

                    sessionDocument.isChecked = this.assessmentTag.some(
                        x => x.fileId === sessionDocument.id
                    );

                });

                this.emitLoaded.emit(true);
            },
            error: (error) => {
                console.log(error);
            }
        });
    }


    public fileOver(e: any): void {
        debugger;
        this.dropZoneOver = e;
    }

    public fileDropped(e: any,type:string): void {
        if (this.isOne2One && type =="Shared") {
            this.toastr.error('One2One lesson not allow to upload shared document');
            return;
        }
        if (this.uploader.queue.length === 0) return;

        $('.loading').show();
        this.uploaderShow = false;

        const formData = new FormData();

        // ⭐ Append ALL files
        this.uploader.queue.forEach((item: any) => {formData.append('file', item._file);});

        const uploadUrl =this.serviceHelper.baseApi +`/api/sessionDocuments/${this.type}/upload/` + this.classSessionId;

        // ⭐ Single API Call
        this.http.post(uploadUrl, formData)
            .subscribe({
                next: () => {
                    $('.loading').hide();
                    this.uploader.clearQueue();
                    this.uploaderShow = true;
                    this.ngOnInit();
                },
                error: () => {
                    $('.loading').hide();
                    this.toastr.error('We were unable to upload your document');
                    this.uploaderShow = true;
                }
            });
    }

    deleteSessionDocument(sessionDocument: SessionDocument): void {
        $('.loading').show();
        this.sessionDocumentsService.delete(this.classSessionId, sessionDocument.id)
            .subscribe(success => {
                this.toastr.error('Document removed successfully');
                this.ngOnInit();
            }, error => {
            });
    };

    sharedPermissions(sessionDocument: SessionDocument): void {
            this.toastr.warning('This feature is coming soon!');
            return;
    }

    setPermissions(sessionDocument: SessionDocument): void {
        debugger;
        
        const modalRef = this.modalService.open(DocumentPermissionModalComponent, { size: 'lg' });

        //set any variables
        modalRef.componentInstance.fileIds = [sessionDocument.id];
        modalRef.componentInstance.type = this.type;
        modalRef.componentInstance.classSessionId = this.classSessionId;
       

        //handle the response

        modalRef.result.then((result) => {
            this.ngOnInit();
        }, (reason) => {
            console.log('dsmissed - closed no action');
        });
    };

    onCheckboxChange(event: any, sessionDocument: SessionDocument): void {
        debugger;
        if (event.target.checked) {
            const modalRef = this.modalService.open(DocumentAssessmentModalComponent, { size: 'lg' });
            modalRef.componentInstance.documentTitle = this.truncateFileName(sessionDocument.name,"Master");
            modalRef.componentInstance.tutorName = this.tutorName;
            modalRef.componentInstance.shareDate = this.sessionStartDate;
            modalRef.result.then((result) => {
                result.classSessionId = this.classSessionId;
                result.tutorUserId = this.tutorUserId;
                result.folderName = this.type;
                result.fileId = sessionDocument.id;
                result.shareDate = this.sessionStartDate;
                
                $('.loading').show();
                this.assessmentService.upsertAssessmentTag(result)
                    .subscribe(
                        (res) => {
                            $('.loading').hide();
                            sessionDocument.isChecked = true;
                            this.toastr.success('Assessment tag upsert successfully');
                            
                        },
                        (error) => {
                            $('.loading').hide();
                            sessionDocument.isChecked = false;
                            this.toastr.error('Something went wrong');
                        }
                    );
                
            }, (reason) => {
                sessionDocument.isChecked = false;
                console.log('dsmissed - closed no action');
            });
        }
        else if (sessionDocument.id && this.classSessionId != '') {
            //alert(this.type + "---" + sessionDocument.id + "---" + this.classSessionId)
            this.assessmentService.removeAssessmentTagByFileId(sessionDocument.id)
                .subscribe(success => {
                    sessionDocument.isChecked = false;
                    $('.loading').hide();
                    this.toastr.error('Assessment tag removed');
                }, error => {
                    $('.loading').hide();
                    this.toastr.error('Something went wrong');
                });
        }
    }
    truncateFileName(fileName: string, type:string): string {
        if (!fileName) return '';
        let limit: number = 40;
        if (type == "Master")
            limit = 28;
        const lastDotIndex = fileName.lastIndexOf('.');

        // No extension found
        if (lastDotIndex === -1) {
            return fileName.length > limit
                ? fileName.substring(0, limit) + '...'
                : fileName;
        }

        const name = fileName.substring(0, lastDotIndex);
        const extension = fileName.substring(lastDotIndex);

        return name.length > limit
            ? name.substring(0, limit) + '...' + extension
            : fileName;
    }

    /* Code for One-To-One file sharing */
    
}