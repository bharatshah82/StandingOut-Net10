import { Component, OnInit, ViewChild, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { CoursesService, ClassSessionsService } from '../../../services/index';

@Component({
    selector: 'app-lesson-time-update-dialog',
    templateUrl: './lesson-time-update-dialog.component.html',
    styleUrls: ['./lesson-time-update-dialog.component.css']
})
export class LessonTimeUpdateDialogComponent implements OnInit {

    fromTime: string = '';
    toTime: string = '';
    selectedDate: string = '';
    
    constructor(public dialogRef: MatDialogRef<LessonTimeUpdateDialogComponent>, @Inject(MAT_DIALOG_DATA) public data: any, private toastr: ToastrService, private coursesService: CoursesService)
    {
    
        const startDate = new Date(data.startDate);

        // Fill selected date
        this.selectedDate = startDate.toISOString().split('T')[0];

        // Fill from time (HH:mm)
        this.fromTime = startDate.getHours().toString().padStart(2, '0') +':' + startDate.getMinutes().toString().padStart(2, '0');

        // End Date
        const endDate = new Date(data.endDate);

        // Fill to time (HH:mm)
        this.toTime = endDate.getHours().toString().padStart(2, '0') + ':' + endDate.getMinutes().toString().padStart(2, '0');
    }

    ngOnInit(): void { }

    private formatDateWithOffset(date: Date): string {

        const pad = (num: number) => String(num).padStart(2, '0');

        const year = date.getFullYear();
        const month = pad(date.getMonth() + 1);
        const day = pad(date.getDate());

        const hours = pad(date.getHours());
        const minutes = pad(date.getMinutes());
        const seconds = pad(date.getSeconds());

        const timezoneOffset = -date.getTimezoneOffset();

        const sign = timezoneOffset >= 0 ? '+' : '-';
        const offsetHours = pad(Math.floor(Math.abs(timezoneOffset) / 60));
        const offsetMinutes = pad(Math.abs(timezoneOffset) % 60);

        return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}${sign}${offsetHours}:${offsetMinutes}`;
    }


    submit() {

        // Create start date-time
        const startDate = new Date(`${this.selectedDate}T${this.fromTime}:00`);

        // Create end date-time
        const endDate = new Date(`${this.selectedDate}T${this.toTime}:00`);


        const payload = {
            courseId: this.data.courseId,
            classSessionId: this.data.classSessionId,
            startDate: this.formatDateWithOffset(startDate),
            endDate: this.formatDateWithOffset(endDate)
        };
        //this.dialogRef.close(payload);

        // Call API here
        this.coursesService.updateLessonTime(payload)
            .subscribe({
                next: (response) => {
                    //console.log('Updated Successfully', response);
                    this.dialogRef.close(payload);
                },
                error: (error) => {
                    console.error(error);
                    this.dialogRef.close(false);
                }
            });


        
    }

    closeDialog() {
        this.dialogRef.close(null);
    }
}