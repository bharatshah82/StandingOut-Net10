import { FormGroup, AbstractControl } from "@angular/forms";
 

export class UtilitiesHelper {    
    checkValidDatePart(part: string, formSubmitted: Boolean, formInvalid: Boolean, formGroup: FormGroup, yearControl: string, monthControl: string, dayControl: string): Boolean {
        var valid: Boolean = null;

        if (formSubmitted === true) {

            if (part == 'year') {
                if (formGroup.value.dateOfBirthYear === undefined || formGroup.value.dateOfBirthYear == null || formGroup.value.dateOfBirthYear == '') {
                    valid = false;
                }
                else if (formGroup.value.dateOfBirthYear > new Date().getFullYear() ||
                    formGroup.value.dateOfBirthYear < new Date(new Date().getFullYear() - 120, new Date().getMonth(), new Date().getDate()).getFullYear() ||
                    formGroup.controls[yearControl].errors) {
                    valid = false;
                }
                else {
                    valid = true;
                }

            } else if (part == 'month') {
                console.log('EH?', formGroup.controls[monthControl].value);
                if ((formInvalid == true || formGroup.controls[monthControl].errors) && (formGroup.controls[monthControl].value <= 0 || formGroup.controls[monthControl].value > 12)) {
                    valid = false;
                } else {
                    valid = true;
                }

            } else {
                if (formGroup.value.dateOfBirthDay === undefined || formGroup.value.dateOfBirthDay == null || formGroup.value.dateOfBirthDay == '') {
                   valid = false;
                }
                else if ((formInvalid == true || formGroup.controls[dayControl].errors) &&
                    ((this.checkValidDatePart('year', formSubmitted, formInvalid, formGroup, yearControl, monthControl, dayControl) && this.checkValidDatePart('month', formSubmitted, formInvalid, formGroup, yearControl, monthControl, dayControl)) ||
                        formGroup.value.dateOfBirthDay > 31)) {
                    valid = false;
                } else {
                    valid = true;
                }
            }
        }

        return valid;
    };

    numberOnly(event): boolean {
        const charCode = (event.which) ? event.which : event.keyCode;
        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        return true;
    };

    lettersOnly(event): boolean {
        //this should allow spaces and hypens

        const charCode = (event.which) ? event.which : event.keyCode;

        var inp = String.fromCharCode(event.keyCode);
        if (/[a-zA-Z- ]/.test(inp)) {
            return true;
        } else {
            return false;
        }
    };

    //get offset for timezone
    //C:\DevSO\standing-out\StandingOutStore\Areas\Tutor\Views\Shared\_Layout.cshtml
    //in above file we have statically wirttent this function but rest of the place using common
    getOffsetOfTimezone(d:any='') {
    
        var offset = d == '' ? new Date().getTimezoneOffset() : d.getTimezoneOffset();
        var o = Math.abs(offset);
        var result = (offset < 0 ? "+" : "-") + ("00" + Math.floor(o / 60)).slice(-2) + ":" + ("00" + (o % 60)).slice(-2);
        return result;
    }

    //to fill out the gape if timezone is in the minus
    toReachGmt(sdate) {
        debugger;
        sdate.setTime(sdate.getTime() + sdate.getTimezoneOffset() * 60 * 1000);
    }

    getDate(date) {
        var d = new Date(date);
       let dt = [
            d.getFullYear(),
            ('0' + (d.getMonth() + 1)).slice(-2),
            ('0' + d.getDate()).slice(-2)
        ].join('-');

        return dt;
    }
    getOffset() {
        var dt = new Date();
        var tz = dt.getTimezoneOffset()/60;
        return -1*tz;
    }
    getDateByTimeZone(sdt) {
        
        var d = new Date(sdt);
        var offsetStr = this.getOffsetOfTimezone();
        const pad = n => n < 10 ? '0' + n : n;
        let nd = d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes()) + ':'
            + pad(d.getSeconds()) + offsetStr;

        return nd;
    }

    getTimeZoneOfDate(dt) {
        let factor = 1;
        let lastIndex = dt.lastIndexOf('+');
        if (lastIndex == -1) {
            lastIndex = dt.lastIndexOf('-');
            factor = -1;
        }
        let sbstr = dt.substr(lastIndex + 1, dt.length - 1);
        let [h, m] = sbstr.split(':');

        let oldStartDate = new Date(dt);
        let currentTimeZone = parseInt(h) * 60 + parseInt(m);
        currentTimeZone = currentTimeZone * factor;
        return currentTimeZone;
    }

    getStartTimeDate(d) {
        let stLength = d.length;
        let stDateStr = d.substring(0, stLength - 6);
        let currTimeZone = this.getOffset() * 60;
        let dateTimeZone = this.getTimeZoneOfDate(d);
        let stDate = new Date(stDateStr);
        if (!this.isDST(stDate) && this.isDST(new Date())) {
            dateTimeZone = dateTimeZone + 60;
        }
        if (this.isDST(stDate) && !this.isDST(new Date())) {
            currTimeZone = currTimeZone + 60;
        }
        stDate.setTime(stDate.getTime() + ((currTimeZone - dateTimeZone) * 60000));
        return stDate;
    }
    isDSTCheck() {
        let d = new Date();
        let jan = new Date(d.getFullYear(), 0, 1).getTimezoneOffset();
        let jul = new Date(d.getFullYear(), 6, 1).getTimezoneOffset();
        return jan == jul ? false : true
        //return Math.max(jan, jul) !== d.getTimezoneOffset();
    }

    isDST(d) {
        var chk = this.isDSTCheck();
        if (!chk)
            return 'NA';
        let jan = new Date(d.getFullYear(), 0, 1).getTimezoneOffset();
        let jul = new Date(d.getFullYear(), 6, 1).getTimezoneOffset();
        return Math.max(jan, jul) !== d.getTimezoneOffset();
    }
    adjustDST(dt) {
        //if start time is not in DST and current time is in DST then -1 hour timezoneDiff
        if (this.isDST(dt) === false && this.isDST(new Date()) === true) {
            dt.setTime(dt.getTime() - (60 * 60000));

        }

        //if start time is in DST and current time is not in DST then +1 hr timezoneDiff
        if (this.isDST(dt) === true && this.isDST(new Date()) === false) {
            dt.setTime(dt.getTime() + (60 * 60000));

        }
    }
    adjustBookingTime(stDate, edDate) {
        //if start time is not in DST and current time is in DST then -1 hour timezoneDiff
        if (this.isDST(stDate) === false && this.isDST(new Date()) === true) {
            stDate.setTime(stDate.getTime() - (60 * 60000));
            edDate.setTime(edDate.getTime() - (60 * 60000));
        }

        //if start time is in DST and current time is not in DST then +1 hr timezoneDiff
        if (this.isDST(stDate) === true && this.isDST(new Date()) === false) {
            stDate.setTime(stDate.getTime() + (60 * 60000));
            edDate.setTime(edDate.getTime() + (60 * 60000));
        }
    }

    getTimeZoneOffsetAddedEvent(data) {
        let stDateTimeZone = new Date(data.startTime).getTimezoneOffset() * -1;
        stDateTimeZone = stDateTimeZone / 60;
        let currentTimeZone = stDateTimeZone;
        if (this.isDST(data.startTime) === true) {
            currentTimeZone = currentTimeZone - 1;
        }
        return [stDateTimeZone, currentTimeZone];
    }
}
