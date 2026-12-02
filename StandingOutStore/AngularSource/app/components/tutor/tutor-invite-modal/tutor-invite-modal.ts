import { Component } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { TutorsService } from '../../../services';
import { ToastrService } from 'ngx-toastr';

@Component({
    selector: 'app-tutor-invite-modal',
    templateUrl: './tutor-invite-modal.html'
})
export class TutorInviteModalComponent {
    constructor(private activeModal: NgbActiveModal, private tutorsService: TutorsService, private toastr: ToastrService) { }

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
        debugger;
        if (this.bulkEmailString != undefined && this.bulkEmailString != '') {
            this.activeModal.close(this.bulkEmailString);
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