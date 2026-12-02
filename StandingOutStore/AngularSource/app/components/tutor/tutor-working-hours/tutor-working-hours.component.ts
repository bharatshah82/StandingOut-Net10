import { Component, OnInit, Input, Output, EventEmitter, SimpleChanges } from '@angular/core';
import { WorkingHour } from '../../../models/index';
import { CompanyService, TutorsService, UsersService } from '../../../services';
import { ToastrService } from 'ngx-toastr';


@Component({
    selector: 'app-tutor-working-hours',
    templateUrl: './tutor-working-hours.component.html',
    styleUrls: ['./tutor-working-hours.component.css']
})
export class TutorWorkingHoursComponent implements OnInit {
    //@Input() workingHours: WorkingHour[] = [];
    //@Output() workingHoursChange = new EventEmitter<any>();
    @Input() tutorId: any;
    workingHours: WorkingHour[] = [];
    workingHourId: any='';
    constructor(private tutorsService: TutorsService, private toastr: ToastrService) { }

    ngOnInit(): void {

    }
    ngOnChanges(changes: SimpleChanges) {
        if (this.tutorId) {
            this.initializeDays();
            this.getTutorWorkingHours();
        }
    }
    initializeDays() {

        this.workingHours = [
            { day: 1, shortName: 'M', dayName: 'Monday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 2, shortName: 'T', dayName: 'Tuesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 3, shortName: 'W', dayName: 'Wednesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 4, shortName: 'T', dayName: 'Thursday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 5, shortName: 'F', dayName: 'Friday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 6, shortName: 'S', dayName: 'Saturday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 7, shortName: 'S', dayName: 'Sunday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
        ];



    }
    toggleDay(day: WorkingHour) {
        day.enabled = !day.enabled;
        if (day.enabled) {
            day.slots = [
                {
                    startTime: '',
                    endTime: ''
                }];
        }
        else {
            day.slots = [];
        }
    }
    getSelectedDays() {
        return this.workingHours.filter(x => x.enabled);
    }
    addBreak(day: WorkingHour) {
        day.slots.push({
            startTime: '',
            endTime: ''
        });
    }
    removeSlot(day: WorkingHour, index: number) {
        day.slots.splice(index, 1);
    }

    isValidTime(slot: any): boolean {
        if (!slot) {
            return false;
        }

        if (!slot.startTime || !slot.endTime) {
            return false;
        }

        const start = slot.startTime.trim();
        const end = slot.endTime.trim();

        // Placeholder values
        if (start === "" || end === "") {
            return false;
        }

        // HH:mm (00:00 - 23:59)
        const timeRegex = /^([01]\d|2[0-3]):([0-5]\d)$/;

        return timeRegex.test(start) && timeRegex.test(end);
    }
    validateTimeRange(slot: any): boolean {
        return slot.startTime.localeCompare(slot.endTime) < 0;
    }
    validateOverlap(day: WorkingHour): boolean {

        const slots = [...day.slots].sort((a, b) => a.startTime.localeCompare(b.startTime));

        for (let i = 0; i < slots.length - 1; i++) {

            const current = slots[i];
            const next = slots[i + 1];

            // Overlap
            if (current.endTime > next.startTime) {
                return false;
            }
        }

        return true;
    }
    validateWorkingHours(): boolean {

        const workingDays = this.getSelectedDays();

        if (!workingDays || workingDays.length === 0) {
            this.toastr.error('Please select at least one working day.');
            return false;
        }

        for (const day of workingDays) {

            if (!day.slots || day.slots.length === 0) {
                this.toastr.error(day.dayName + ' has no working hours.');
                return false;
            }

            const duplicate = new Set<string>();

            for (const slot of day.slots) {
                if (!this.isValidTime(slot)) {
                    this.toastr.error('Please enter a valid start and end time for ' + day.dayName);
                    return false;
                }

                if (!this.validateTimeRange(slot)) {
                    this.toastr.error('End time must be greater than start time for ' + day.dayName);
                    return false;
                }

                const key = slot.startTime + "-" + slot.endTime;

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
    }
    save() {

        if (!this.validateWorkingHours()) {
            return;
        }

        const workingHours = this.getSelectedDays();

        if (!workingHours || workingHours.length === 0) {
            this.toastr.warning('lease configure your working hours at least one working day.');
            return;
        }

        const request: any = {
            tutorId: this.tutorId,
            timezone: Intl.DateTimeFormat().resolvedOptions().timeZone,
            workingHoursData: workingHours
        };

        if (this.workingHourId) {
            request.workingHourId = this.workingHourId;
        }
        
        this.tutorsService.saveTutorWorkingHours(request).subscribe(result => {
            this.toastr.success('Working hours saved successfully.');
        });
    }
    getTutorWorkingHours() {
            this.tutorsService.getTutorWorkingHours(this.tutorId).subscribe(result => {
                if (result) {
                    workingHourId: this.workingHourId ?? null,
                    this.workingHours = this.workingHours.map(day => {
                        const existing = result.workingHoursData.find(x => x.day === day.day);
                        return existing ? { ...day, ...existing } : day;
                    });
                }
            });
    }
    showInformation() {
        return;
    }
}
