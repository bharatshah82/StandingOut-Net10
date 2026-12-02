"use strict";
var __assign = (this && this.__assign) || function () {
    __assign = Object.assign || function(t) {
        for (var s, i = 1, n = arguments.length; i < n; i++) {
            s = arguments[i];
            for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p))
                t[p] = s[p];
        }
        return t;
    };
    return __assign.apply(this, arguments);
};
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
var __spreadArray = (this && this.__spreadArray) || function (to, from) {
    for (var i = 0, il = from.length, j = to.length; i < il; i++, j++)
        to[j] = from[i];
    return to;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.TutorWorkingHoursComponent = void 0;
var core_1 = require("@angular/core");
var services_1 = require("../../../services");
var ngx_toastr_1 = require("ngx-toastr");
var TutorWorkingHoursComponent = /** @class */ (function () {
    function TutorWorkingHoursComponent(tutorsService, toastr) {
        this.tutorsService = tutorsService;
        this.toastr = toastr;
        this.workingHours = [];
        this.workingHourId = '';
    }
    TutorWorkingHoursComponent.prototype.ngOnInit = function () {
    };
    TutorWorkingHoursComponent.prototype.ngOnChanges = function (changes) {
        if (this.tutorId) {
            this.initializeDays();
            this.getTutorWorkingHours();
        }
    };
    TutorWorkingHoursComponent.prototype.initializeDays = function () {
        this.workingHours = [
            { day: 1, shortName: 'M', dayName: 'Monday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 2, shortName: 'T', dayName: 'Tuesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 3, shortName: 'W', dayName: 'Wednesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 4, shortName: 'T', dayName: 'Thursday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 5, shortName: 'F', dayName: 'Friday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 6, shortName: 'S', dayName: 'Saturday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 7, shortName: 'S', dayName: 'Sunday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
        ];
    };
    TutorWorkingHoursComponent.prototype.toggleDay = function (day) {
        day.enabled = !day.enabled;
        if (day.enabled) {
            day.slots = [
                {
                    startTime: '',
                    endTime: ''
                }
            ];
        }
        else {
            day.slots = [];
        }
    };
    TutorWorkingHoursComponent.prototype.getSelectedDays = function () {
        return this.workingHours.filter(function (x) { return x.enabled; });
    };
    TutorWorkingHoursComponent.prototype.addBreak = function (day) {
        day.slots.push({
            startTime: '',
            endTime: ''
        });
    };
    TutorWorkingHoursComponent.prototype.removeSlot = function (day, index) {
        day.slots.splice(index, 1);
    };
    TutorWorkingHoursComponent.prototype.isValidTime = function (slot) {
        if (!slot) {
            return false;
        }
        if (!slot.startTime || !slot.endTime) {
            return false;
        }
        var start = slot.startTime.trim();
        var end = slot.endTime.trim();
        // Placeholder values
        if (start === "" || end === "") {
            return false;
        }
        // HH:mm (00:00 - 23:59)
        var timeRegex = /^([01]\d|2[0-3]):([0-5]\d)$/;
        return timeRegex.test(start) && timeRegex.test(end);
    };
    TutorWorkingHoursComponent.prototype.validateTimeRange = function (slot) {
        return slot.startTime.localeCompare(slot.endTime) < 0;
    };
    TutorWorkingHoursComponent.prototype.validateOverlap = function (day) {
        var slots = __spreadArray([], day.slots).sort(function (a, b) { return a.startTime.localeCompare(b.startTime); });
        for (var i = 0; i < slots.length - 1; i++) {
            var current = slots[i];
            var next = slots[i + 1];
            // Overlap
            if (current.endTime > next.startTime) {
                return false;
            }
        }
        return true;
    };
    TutorWorkingHoursComponent.prototype.validateWorkingHours = function () {
        var workingDays = this.getSelectedDays();
        if (!workingDays || workingDays.length === 0) {
            this.toastr.error('Please select at least one working day.');
            return false;
        }
        for (var _i = 0, workingDays_1 = workingDays; _i < workingDays_1.length; _i++) {
            var day = workingDays_1[_i];
            if (!day.slots || day.slots.length === 0) {
                this.toastr.error(day.dayName + ' has no working hours.');
                return false;
            }
            var duplicate = new Set();
            for (var _a = 0, _b = day.slots; _a < _b.length; _a++) {
                var slot = _b[_a];
                if (!this.isValidTime(slot)) {
                    this.toastr.error('Please enter a valid start and end time for ' + day.dayName);
                    return false;
                }
                if (!this.validateTimeRange(slot)) {
                    this.toastr.error('End time must be greater than start time for ' + day.dayName);
                    return false;
                }
                var key = slot.startTime + "-" + slot.endTime;
                if (duplicate.has(key)) {
                    this.toastr.error('Duplicate working hours found on ' + day.dayName);
                    return false;
                }
                duplicate.add(key);
            }
            if (!this.validateOverlap(day)) {
                this.toastr.error('Working hours overlap on ' + day.dayName);
                return false;
            }
        }
        return true;
    };
    TutorWorkingHoursComponent.prototype.save = function () {
        var _this = this;
        if (!this.validateWorkingHours()) {
            return;
        }
        var workingHours = this.getSelectedDays();
        if (!workingHours || workingHours.length === 0) {
            this.toastr.warning('lease configure your working hours at least one working day.');
            return;
        }
        var request = {
            tutorId: this.tutorId,
            timezone: Intl.DateTimeFormat().resolvedOptions().timeZone,
            workingHoursData: workingHours
        };
        if (this.workingHourId) {
            request.workingHourId = this.workingHourId;
        }
        this.tutorsService.saveTutorWorkingHours(request).subscribe(function (result) {
            _this.toastr.success('Working hours saved successfully.');
        });
    };
    TutorWorkingHoursComponent.prototype.getTutorWorkingHours = function () {
        var _this = this;
        this.tutorsService.getTutorWorkingHours(this.tutorId).subscribe(function (result) {
            var _a;
            if (result) {
                workingHourId: (_a = _this.workingHourId) !== null && _a !== void 0 ? _a : null,
                    _this.workingHours = _this.workingHours.map(function (day) {
                        var existing = result.workingHoursData.find(function (x) { return x.day === day.day; });
                        return existing ? __assign(__assign({}, day), existing) : day;
                    });
            }
        });
    };
    TutorWorkingHoursComponent.prototype.showInformation = function () {
        return;
    };
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], TutorWorkingHoursComponent.prototype, "tutorId", void 0);
    TutorWorkingHoursComponent = __decorate([
        core_1.Component({
            selector: 'app-tutor-working-hours',
            templateUrl: './tutor-working-hours.component.html',
            styleUrls: ['./tutor-working-hours.component.css']
        }),
        __metadata("design:paramtypes", [services_1.TutorsService, ngx_toastr_1.ToastrService])
    ], TutorWorkingHoursComponent);
    return TutorWorkingHoursComponent;
}());
exports.TutorWorkingHoursComponent = TutorWorkingHoursComponent;
//# sourceMappingURL=tutor-working-hours.component.js.map