import { Component, OnInit } from '@angular/core';
import * as $ from 'jquery';
import { FormGroup, Validators, FormBuilder } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';


@Component({
  selector: 'app-document-assessment-modal',
  templateUrl: './document-assessment-modal.component.html',
  styleUrls: ['./document-assessment-modal.component.css']
})
export class DocumentAssessmentModalComponent implements OnInit {

    assessmentForm: FormGroup;
    submitted = false;
    documentTitle: string;
    tutorName: string;
    shareDate: string;

    constructor(private toastr: ToastrService, private formBuilder: FormBuilder, private activeModal: NgbActiveModal)
    {
    }

    ngOnInit(): void {
        debugger;
        const today = new Date(this.shareDate);
        const formattedDate = today.toISOString().split('T')[0]; // yyyy-MM-dd
        this.assessmentForm = this.formBuilder.group({
            documentTitle: [this.documentTitle?.split('.')[0], Validators.required],
            courseCode: ['', Validators.required],
            moduleLeader: [this.tutorName,null],
            sharedDate: [formattedDate,null],
            completionDate: ['', Validators.required]
        });
    }
    get f() {
        return this.assessmentForm.controls;
    }

    submit(): void {
        debugger;
        this.submitted = true;
        // validation check
        if (this.assessmentForm.invalid) {
            return;
        }
        const payload = this.assessmentForm.value;
        this.activeModal.close(payload);
        

        
    }

    closeModal() {
        this.activeModal.dismiss(null);
    };
}
