import { Component, OnInit } from '@angular/core';
import { ToastrService } from "ngx-toastr";
import { AssessmentFile } from '../../../models/index';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import * as $ from 'jquery';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';


@Component({
    selector: 'app-assessment-file-modal',
    templateUrl: './assessment-file-modal.component.html',
    styleUrls: ['./assessment-file-modal.component.css']
})
export class AssessmentFileModalComponent implements OnInit {
    showModal: boolean = false;
    fileUrl: SafeResourceUrl;
    fileObj: AssessmentFile = null;
    constructor(private sanitizer: DomSanitizer, private activeModal: NgbActiveModal) { }

    ngOnInit(): void {
        this.viewFile(this.fileObj)
    }

    viewFile(fileObj: any): void {
        debugger;
        let url = '';
        const mode = fileObj.isEdit ? 'edit' : 'preview';
        
        switch (fileObj.mimeType) {
            case 'application/vnd.google-apps.document':
            case 'application/vnd.openxmlformats-officedocument.wordprocessingml.document':
                url = `https://docs.google.com/document/d/${fileObj.fileId}/${mode}`;
                break;

            case 'text/csv':
            case 'text/plain':
                url = `https://drive.google.com/file/d/${fileObj.fileId}/preview`;
                break;

            case 'application/vnd.google-apps.spreadsheet':
            case 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet':
                url = `https://docs.google.com/spreadsheets/d/${fileObj.fileId}/${mode}`;
                break;

            case 'application/vnd.google-apps.presentation':
            case 'application/vnd.openxmlformats-officedocument.presentationml.presentation':
                url = `https://docs.google.com/presentation/d/${fileObj.fileId}/${mode}`;
                break;

            case 'application/pdf':
                url = `https://drive.google.com/file/d/${fileObj.fileId}/preview`;
                break;

            case 'image/png':
            case 'image/jpeg':
            case 'image/jpg':
            case 'image/gif':
            case 'image/webp':
                url = `https://drive.google.com/file/d/${fileObj.fileId}/preview`;
                break;

            default:

                url = `https://drive.google.com/file/d/${fileObj.fileId}/preview`;
                break;
        }
        this.fileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
        this.showModal = true;
        $('.loading').hide();
    }

    closeModal() {
        this.activeModal.close(null);
    };

}
