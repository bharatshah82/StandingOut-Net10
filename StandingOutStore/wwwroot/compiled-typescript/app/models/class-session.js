"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.TimeSlot = exports.SessionRequestList = exports.WeeklyBillingSummary = exports.ClassSession = void 0;
var ClassSession = /** @class */ (function () {
    function ClassSession() {
        this.disableDateEdit = false;
        this.isUnder16 = false;
        this.scheduleType = 'Never';
    }
    return ClassSession;
}());
exports.ClassSession = ClassSession;
var WeeklyBillingSummary = /** @class */ (function () {
    function WeeklyBillingSummary() {
    }
    return WeeklyBillingSummary;
}());
exports.WeeklyBillingSummary = WeeklyBillingSummary;
var SessionRequestList = /** @class */ (function () {
    function SessionRequestList() {
        this.requiresGoogleAccount = true;
        this.inviteEmails = [];
        this.timeSlots = [];
        this.isUnder18 = false;
    }
    return SessionRequestList;
}());
exports.SessionRequestList = SessionRequestList;
var TimeSlot = /** @class */ (function () {
    function TimeSlot() {
    }
    return TimeSlot;
}());
exports.TimeSlot = TimeSlot;
//# sourceMappingURL=class-session.js.map