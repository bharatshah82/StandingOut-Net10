import { Component, OnInit, Input, Inject, ViewEncapsulation } from '@angular/core';
import { MatDialog, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { SettingsService } from '../../../services';

@Component({
    selector: 'app-checkout-course-details-dialog',
    templateUrl: './checkout-course-details-dialog.component.html',
    styleUrls: ['./checkout-course-details-dialog.component.css'],
    encapsulation: ViewEncapsulation.None
})
export class CheckoutCourseDetailsDialogComponent {

    courseId: string;
    isFreeCourse: boolean=false;
    parentStudentUserTypes: string = 'child';
    constructor(
        public dialogRef: MatDialogRef<CheckoutCourseDetailsDialogComponent>,
        private settingsService: SettingsService,
        @Inject(MAT_DIALOG_DATA) public data) {
        debugger;
        this.courseId = data.courseId;
        this.isFreeCourse = data.isFreeCourse;
    }
    closeLessonDialog(): void {
        this.dialogRef.close();
    }

    exsistingUser() {
        debugger;
        //window.location.href = '/course-sign-in/' + this.courseId;
        //window.location.href = '/course-sign-in/' + this.courseId + '/Others';

        this.settingsService.getIdentitySiteUrl()
            .subscribe(success => {
                window.location.href = window.location.origin + '/Account/Login?returnUrl=' + window.location.origin + '/course-sign-in/' + this.courseId + '/Others';
            }, error => {
            });
        return true;


        
    }

    newUser() {
        
        //$('#exUser').removeClass('btn-fill')
        //$('#nwUser').addClass('btn-fill');
        $('#aboutYouPage').css('display', 'block');
        if (this.isFreeCourse) {
            $('#row1').css('display', 'block');
            this.parentStudentUserTypes = 'child';
            $('#parent').click();
            
        }
        else {
            $('#row2').css('display', 'flex');
        }
    }

    onAboutCourseSelections(userType) {
        debugger;
        this.parentStudentUserTypes = userType;
    }

    doRegister() {
        debugger;
        if (this.parentStudentUserTypes == 'child') {
            this.settingsService.getIdentitySiteUrl()
                .subscribe(success => {
                    window.location.href =  window.location.origin + '/Account/Register?returnUrl=' + window.location.origin + '/course-student-enroll/' + this.courseId
                }, error => {
                });
            return true;
        }
        if (this.parentStudentUserTypes == 'parent') {
            this.settingsService.getIdentitySiteUrl()
                .subscribe(success => {
                    window.location.href =  window.location.origin + '/Account/Register?returnUrl=' + window.location.origin + '/course-guardian-enroll/' + this.courseId
                }, error => {
                });
            return true;
        }
    }

}

