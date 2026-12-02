"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.UtilitiesHelper = void 0;
var UtilitiesHelper = /** @class */ (function () {
    function UtilitiesHelper() {
    }
    UtilitiesHelper.prototype.checkValidDatePart = function (part, formSubmitted, formInvalid, formGroup, yearControl, monthControl, dayControl) {
        var valid = null;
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
            }
            else if (part == 'month') {
                console.log('EH?', formGroup.controls[monthControl].value);
                if ((formInvalid == true || formGroup.controls[monthControl].errors) && (formGroup.controls[monthControl].value <= 0 || formGroup.controls[monthControl].value > 12)) {
                    valid = false;
                }
                else {
                    valid = true;
                }
            }
            else {
                if (formGroup.value.dateOfBirthDay === undefined || formGroup.value.dateOfBirthDay == null || formGroup.value.dateOfBirthDay == '') {
                    valid = false;
                }
                else if ((formInvalid == true || formGroup.controls[dayControl].errors) &&
                    ((this.checkValidDatePart('year', formSubmitted, formInvalid, formGroup, yearControl, monthControl, dayControl) && this.checkValidDatePart('month', formSubmitted, formInvalid, formGroup, yearControl, monthControl, dayControl)) ||
                        formGroup.value.dateOfBirthDay > 31)) {
                    valid = false;
                }
                else {
                    valid = true;
                }
            }
        }
        return valid;
    };
    ;
    UtilitiesHelper.prototype.numberOnly = function (event) {
        var charCode = (event.which) ? event.which : event.keyCode;
        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        return true;
    };
    ;
    UtilitiesHelper.prototype.lettersOnly = function (event) {
        //this should allow spaces and hypens
        var charCode = (event.which) ? event.which : event.keyCode;
        var inp = String.fromCharCode(event.keyCode);
        if (/[a-zA-Z- ]/.test(inp)) {
            return true;
        }
        else {
            return false;
        }
    };
    ;
    //get offset for timezone
    //C:\DevSO\standing-out\StandingOutStore\Areas\Tutor\Views\Shared\_Layout.cshtml
    //in above file we have statically wirttent this function but rest of the place using common
    UtilitiesHelper.prototype.getOffsetOfTimezone = function (d) {
        if (d === void 0) { d = ''; }
        var offset = d == '' ? new Date().getTimezoneOffset() : d.getTimezoneOffset();
        var o = Math.abs(offset);
        var result = (offset < 0 ? "+" : "-") + ("00" + Math.floor(o / 60)).slice(-2) + ":" + ("00" + (o % 60)).slice(-2);
        return result;
    };
    //to fill out the gape if timezone is in the minus
    UtilitiesHelper.prototype.toReachGmt = function (sdate) {
        debugger;
        sdate.setTime(sdate.getTime() + sdate.getTimezoneOffset() * 60 * 1000);
    };
    UtilitiesHelper.prototype.getDate = function (date) {
        var d = new Date(date);
        var dt = [
            d.getFullYear(),
            ('0' + (d.getMonth() + 1)).slice(-2),
            ('0' + d.getDate()).slice(-2)
        ].join('-');
        return dt;
    };
    UtilitiesHelper.prototype.getOffset = function () {
        var dt = new Date();
        var tz = dt.getTimezoneOffset() / 60;
        return -1 * tz;
    };
    UtilitiesHelper.prototype.getDateByTimeZone = function (sdt) {
        var d = new Date(sdt);
        var offsetStr = this.getOffsetOfTimezone();
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        var nd = d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes()) + ':'
            + pad(d.getSeconds()) + offsetStr;
        return nd;
    };
    UtilitiesHelper.prototype.getTimeZoneOfDate = function (dt) {
        var factor = 1;
        var lastIndex = dt.lastIndexOf('+');
        if (lastIndex == -1) {
            lastIndex = dt.lastIndexOf('-');
            factor = -1;
        }
        var sbstr = dt.substr(lastIndex + 1, dt.length - 1);
        var _a = sbstr.split(':'), h = _a[0], m = _a[1];
        var oldStartDate = new Date(dt);
        var currentTimeZone = parseInt(h) * 60 + parseInt(m);
        currentTimeZone = currentTimeZone * factor;
        return currentTimeZone;
    };
    UtilitiesHelper.prototype.getStartTimeDate = function (d) {
        var stLength = d.length;
        var stDateStr = d.substring(0, stLength - 6);
        var currTimeZone = this.getOffset() * 60;
        var dateTimeZone = this.getTimeZoneOfDate(d);
        var stDate = new Date(stDateStr);
        if (!this.isDST(stDate) && this.isDST(new Date())) {
            dateTimeZone = dateTimeZone + 60;
        }
        if (this.isDST(stDate) && !this.isDST(new Date())) {
            currTimeZone = currTimeZone + 60;
        }
        stDate.setTime(stDate.getTime() + ((currTimeZone - dateTimeZone) * 60000));
        return stDate;
    };
    UtilitiesHelper.prototype.isDSTCheck = function () {
        var d = new Date();
        var jan = new Date(d.getFullYear(), 0, 1).getTimezoneOffset();
        var jul = new Date(d.getFullYear(), 6, 1).getTimezoneOffset();
        return jan == jul ? false : true;
        //return Math.max(jan, jul) !== d.getTimezoneOffset();
    };
    UtilitiesHelper.prototype.isDST = function (d) {
        var chk = this.isDSTCheck();
        if (!chk)
            return 'NA';
        var jan = new Date(d.getFullYear(), 0, 1).getTimezoneOffset();
        var jul = new Date(d.getFullYear(), 6, 1).getTimezoneOffset();
        return Math.max(jan, jul) !== d.getTimezoneOffset();
    };
    UtilitiesHelper.prototype.adjustDST = function (dt) {
        //if start time is not in DST and current time is in DST then -1 hour timezoneDiff
        if (this.isDST(dt) === false && this.isDST(new Date()) === true) {
            dt.setTime(dt.getTime() - (60 * 60000));
        }
        //if start time is in DST and current time is not in DST then +1 hr timezoneDiff
        if (this.isDST(dt) === true && this.isDST(new Date()) === false) {
            dt.setTime(dt.getTime() + (60 * 60000));
        }
    };
    UtilitiesHelper.prototype.adjustBookingTime = function (stDate, edDate) {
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
    };
    UtilitiesHelper.prototype.getTimeZoneOffsetAddedEvent = function (data) {
        var stDateTimeZone = new Date(data.startTime).getTimezoneOffset() * -1;
        stDateTimeZone = stDateTimeZone / 60;
        var currentTimeZone = stDateTimeZone;
        if (this.isDST(data.startTime) === true) {
            currentTimeZone = currentTimeZone - 1;
        }
        return [stDateTimeZone, currentTimeZone];
    };
    return UtilitiesHelper;
}());
exports.UtilitiesHelper = UtilitiesHelper;
//# sourceMappingURL=utilities.helper.js.map