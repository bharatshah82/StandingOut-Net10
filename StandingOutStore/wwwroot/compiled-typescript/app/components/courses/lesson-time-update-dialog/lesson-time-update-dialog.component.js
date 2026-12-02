"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
var __param = (this && this.__param) || function (paramIndex, decorator) {
    return function (target, key) { decorator(target, key, paramIndex); }
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.LessonTimeUpdateDialogComponent = void 0;
var core_1 = require("@angular/core");
var dialog_1 = require("@angular/material/dialog");
var ngx_toastr_1 = require("ngx-toastr");
var index_1 = require("../../../services/index");
var LessonTimeUpdateDialogComponent = /** @class */ (function () {
    function LessonTimeUpdateDialogComponent(dialogRef, data, toastr, coursesService) {
        this.dialogRef = dialogRef;
        this.data = data;
        this.toastr = toastr;
        this.coursesService = coursesService;
        this.fromTime = '';
        this.toTime = '';
        this.selectedDate = '';
        var startDate = new Date(data.startDate);
        // Fill selected date
        this.selectedDate = startDate.toISOString().split('T')[0];
        // Fill from time (HH:mm)
        this.fromTime = startDate.getHours().toString().padStart(2, '0') + ':' + startDate.getMinutes().toString().padStart(2, '0');
        // End Date
        var endDate = new Date(data.endDate);
        // Fill to time (HH:mm)
        this.toTime = endDate.getHours().toString().padStart(2, '0') + ':' + endDate.getMinutes().toString().padStart(2, '0');
    }
    LessonTimeUpdateDialogComponent.prototype.ngOnInit = function () { };
    LessonTimeUpdateDialogComponent.prototype.formatDateWithOffset = function (date) {
        var pad = function (num) { return String(num).padStart(2, '0'); };
        var year = date.getFullYear();
        var month = pad(date.getMonth() + 1);
        var day = pad(date.getDate());
        var hours = pad(date.getHours());
        var minutes = pad(date.getMinutes());
        var seconds = pad(date.getSeconds());
        var timezoneOffset = -date.getTimezoneOffset();
        var sign = timezoneOffset >= 0 ? '+' : '-';
        var offsetHours = pad(Math.floor(Math.abs(timezoneOffset) / 60));
        var offsetMinutes = pad(Math.abs(timezoneOffset) % 60);
        return year + "-" + month + "-" + day + "T" + hours + ":" + minutes + ":" + seconds + sign + offsetHours + ":" + offsetMinutes;
    };
    LessonTimeUpdateDialogComponent.prototype.submit = function () {
        var _this = this;
        // Create start date-time
        var startDate = new Date(this.selectedDate + "T" + this.fromTime + ":00");
        // Create end date-time
        var endDate = new Date(this.selectedDate + "T" + this.toTime + ":00");
        var payload = {
            courseId: this.data.courseId,
            classSessionId: this.data.classSessionId,
            startDate: this.formatDateWithOffset(startDate),
            endDate: this.formatDateWithOffset(endDate)
        };
        //this.dialogRef.close(payload);
        // Call API here
        this.coursesService.updateLessonTime(payload)
            .subscribe({
            next: function (response) {
                //console.log('Updated Successfully', response);
                _this.dialogRef.close(payload);
            },
            error: function (error) {
                console.error(error);
                _this.dialogRef.close(false);
            }
        });
    };
    LessonTimeUpdateDialogComponent.prototype.closeDialog = function () {
        this.dialogRef.close(null);
    };
    LessonTimeUpdateDialogComponent = __decorate([
        core_1.Component({
            selector: 'app-lesson-time-update-dialog',
            templateUrl: './lesson-time-update-dialog.component.html',
            styleUrls: ['./lesson-time-update-dialog.component.css']
        }),
        __param(1, core_1.Inject(dialog_1.MAT_DIALOG_DATA)),
        __metadata("design:paramtypes", [dialog_1.MatDialogRef, Object, ngx_toastr_1.ToastrService, index_1.CoursesService])
    ], LessonTimeUpdateDialogComponent);
    return LessonTimeUpdateDialogComponent;
}());
exports.LessonTimeUpdateDialogComponent = LessonTimeUpdateDialogComponent;
//# sourceMappingURL=lesson-time-update-dialog.component.js.map