import { Component } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ToastrService } from 'ngx-toastr';


@Component({
    selector: 'app-student-invite-modal',
    templateUrl: 'student-invite-modal.html',
    styleUrls: ['student-invite-modal.css'],
})
export class StudentInviteModalComponent {
    constructor(private activeModal: NgbActiveModal, private toastr: ToastrService) { }

    selectedAgeGroup: string;
    bulkEmailString: string;

    validateEmail(emailIds) {
        const regularExpression = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
        for (var i = 0; i < emailIds.length; i++) {
            var isEmailValid = regularExpression.test(String(emailIds[i]).toLowerCase());
            if (!isEmailValid) {
                this.toastr.error('Please enter valid email address!');
                return false
            }
        }
        return true;
    }
    submit(): void {

        if (this.selectedAgeGroup == undefined || this.selectedAgeGroup == '') {
            this.toastr.error('Please select age group!');
            return;
        }
        if (this.bulkEmailString == undefined || this.bulkEmailString == '') {
            this.toastr.error('Please enter email!');
            return;
        }
        if ((this.bulkEmailString != undefined && this.bulkEmailString != '') && (this.selectedAgeGroup != undefined && this.selectedAgeGroup != '')) {
            const emailIds = this.bulkEmailString.split(",").map(x => x.trim()).filter(x => x !== '');
            if (this.validateEmail(emailIds)) {
                var result = {emailIds: emailIds, ageGroup: this.selectedAgeGroup }
                this.activeModal.close(result);
            }
         
        }
    }
    closeModal(): void {
        this.activeModal.dismiss(null);
    }

    onFileSelected(event: any): void {
        const file: File = event.target.files[0];
        if (!file) return;

        const reader = new FileReader();

        reader.onload = (e: any) => {
            let content: string = e.target.result;
            content = content.replace(/\r?\n/g, ',');
            const emails = content
                .split(',')
                .map(x => x.trim())
                .filter(x => x.length > 0);

            if (emails.length === 0) {
                this.toastr.error('File does not contain valid emails');
                return;
            }
            if (this.validateEmail(emails)) {
                this.bulkEmailString = emails.join(', ');
            }
        };

        reader.onerror = () => {
            this.toastr.error('Error reading file');
        };

        reader.readAsText(file);
    }

    
}