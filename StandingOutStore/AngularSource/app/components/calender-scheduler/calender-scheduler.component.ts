import { Component, OnInit, AfterViewInit, ViewChild, Inject, EventEmitter, Output, Input, SimpleChanges, ChangeDetectorRef, HostListener } from '@angular/core';
import { CalendarOptions } from '@fullcalendar/angular'; // useful for typechecking
import { FullCalendarComponent } from '@fullcalendar/angular';
import { EventInput, Calendar, DateEnv, elementClosest } from '@fullcalendar/core';
import dayGridPlugin from '@fullcalendar/daygrid';
import timeGrigPlugin from '@fullcalendar/timegrid';
import interactionPlugin from '@fullcalendar/interaction';
import { MatDialog } from '@angular/material/dialog';
import { AvailabilityDialog } from './availability-dialog';
import { TutorInfoDialogComponent } from '../tutor/tutors-index/tutor-info-dialog.component';
import { ToastrService } from 'ngx-toastr';
import { CoursesService, TutorsService } from '../../services';
import { UtilitiesHelper } from '../../helpers';
import { async } from '@angular/core/testing';
import { WorkingHour } from '../../models/index';
import { DatePipe } from '@angular/common';



@Component({
    selector: 'app-calender-scheduler',
    templateUrl: './calender-scheduler.component.html',
    styleUrls: ['./calender-scheduler.component.scss']
})
export class CalenderSchedulerComponent implements OnInit, AfterViewInit {
    public events;
    public selectedWeekIndex;
    @Input() fromPage: any;
    @Input() isWorkingHoursVisible: boolean = false; 
    @Input() isWeekVisible: boolean = true;
    @Input() isViewOnly: boolean = false;
    @Input() tutorEvents: any;
    @Input() tutorId: any;
    @Input() registerdEvents: any;
    @Input() isDateEventEditable: boolean = true;
    @Input() bookedSlot: any;
    @Input() isBookedSlotVisible: boolean = false;
    @Input() showAvailabilityPopup: boolean = true;
    @Input() courseId: any;
    @Input() ownerId: any;
    @Output() getEventsOnSidebar = new EventEmitter<any>();
    @Output() renderComplete = new EventEmitter<any>();
    @Input() fromSettingPage: boolean = false;
    @Input() saveAvailability: () => void;

    
    workingHourId: any = '';
    workingHours: WorkingHour[] | null = null;
    isTutorWorkingHoursExist: boolean = false;
    /*workingHours: WorkingHour[] = [];*/
    public addedEvents = [];
    public newChange: boolean = false;
    public deletedEvents = [];
    public eventOnDate = {};
    public bookedSlotObj = {};
    clickedEvent: any = [];
    monthEvents: any = {};
    settingCalendarBookedCount = 0;

    calendarOptions: CalendarOptions = {
        initialView: 'dayGridMonth',//dayGridMonth,timeGridDay
        editable: true,
        headerToolbar: {
            left: 'prev,title,next today',
            center: '',
            right: '',
        },
        customButtons: {
            next: {
                text: 'next',
                click: async (e) => {

                    $('#slot-loding').show();
                    this.calendarComponent.getApi().next();
                    let calendarSerialNumber: any = localStorage.getItem('calendarSerialNumbar');
                    if (calendarSerialNumber) {
                        calendarSerialNumber = JSON.parse(calendarSerialNumber);
                    }
                    else {
                        calendarSerialNumber = {};
                    }
                    setTimeout(async () => {
                        let nextDate = this.calendarComponent.getApi().getDate();
                        let monthDt = [nextDate.getFullYear(), ('0' + (nextDate.getMonth() + 1)).slice(-2)].join('-');

                        if (this.monthEvents[monthDt] && this.monthEvents[monthDt].visited == false) {
                            this.monthEvents[monthDt].visited = true;
                            let promises = this.monthEvents[monthDt]['events'].map(async event => { await this.addEvent(event, calendarSerialNumber) });
                            await Promise.all(promises);
                            this.calendarApi.render();
                        }
                        $('#slot-loding').hide();
                    }, 500);
                }
            }
        },
        dateClick: this.onDateClick.bind(this), // bind is important!,
        eventClick: this.onEventClick.bind(this),
        //eventOrder: 'slotType',
        eventContent: function (arg) {
            let titleClass = arg.event.extendedProps.custom.titleClass ? arg.event.extendedProps.custom.titleClass : "ava-slot";
            let serialNumber = arg.event.extendedProps.custom.serialNumber ? arg.event.extendedProps.custom.serialNumber : '';
            let titleHtml = `<span class="${titleClass}"><small>${serialNumber}</small>${arg.event.title}</span>`
            return { html: titleHtml }
        },
        datesSet: this.onDatesChanged.bind(this),

    };

    @ViewChild('fullcalendar') calendarComponent: FullCalendarComponent;

    calendarEvents: EventInput[] = [];

    calendarPlugins = [dayGridPlugin, timeGrigPlugin, interactionPlugin];

    calendarApi: Calendar;
    initialized = false;
    
    highlightWorkingDays() {

        if (this.workingHours == null)
            return;

        
        const today = new Date().toISOString().substring(0, 10);

        document.querySelectorAll('td.fc-daygrid-day').forEach((cell: any) => {

            // Reset previous colors
            cell.style.backgroundColor = '';

            const frame = cell.querySelector('.fc-daygrid-day-frame');
            if (frame) {
                (frame as HTMLElement).style.backgroundColor = '';
            }

            const date = cell.getAttribute('data-date');

            if (!date)
                return;

            // Don't color today
            if (date === today)
                return;

            const d = new Date(date);

            const day = d.getDay();
            
            const workingDay = this.workingHours.find(x => x.day === day &&  x.enabled);

            if (workingDay) {

                cell.style.backgroundColor = '#d9fdd3';

                if (frame) {
                    (frame as HTMLElement).style.backgroundColor = '#d9fdd3';
                }
            }
        });

    }


    onDatesChanged() {

        // Wait until FullCalendar has rendered the new month
        setTimeout(() => {
            this.highlightWorkingDays();
        }, 0);

    }
    constructor(public dialog: MatDialog, private changeDetectorRef: ChangeDetectorRef, private toastr: ToastrService, private coursesService: CoursesService, private utilities: UtilitiesHelper, private tutorsService: TutorsService, private datePipe: DatePipe) { }

    @HostListener('window:resize', ['$event'])
    onResize(event) {
        if (this.isMobile()) {
            this.calendarApi.changeView('timeGridDay');

        } else {
            this.calendarApi.changeView('dayGridMonth');
        }
        this.calendarApi.render();
    }
    async addEvent(event, calendarSerialNumber) {

        if (calendarSerialNumber[event.id]) {
            event.custom.serialNumber = calendarSerialNumber[event.id].serialNumber;
            event.custom.titleClass = calendarSerialNumber[event.id].titleClass;
        }

        const existing = this.calendarApi.getEventById(event.id);

        if (!existing) {
            this.calendarApi.addEvent(event);
        }
    }

    getScreenSize(event?) {
        let scrHeight = window.innerHeight;
        let scrWidth = window.innerWidth;


        if (scrWidth <= 1025) {
            setTimeout(() => {
                $('tr.fc-scrollgrid-section-body').eq(0).hide();
                $('.mfs').css('display', 'none');
                $('#monthChangeButtons').css('display', 'block');
            }, 300)
        } else {
            //$('#monthChangeButtons').css('display', 'none');
            $('.mfs').css('display', 'block');
        }

        if (scrWidth >= 1350) {
            setTimeout(() => {
                $('.mfs').css('display', 'block');
            }, 300)
        }

        if (scrWidth <= 768) {
            setTimeout(() => {
                $('.fc-today-button').addClass('col-12');
                $('button.fc-today-button.fc-button.fc-button-primary.col-12').css('margin-left', '0');
            }, 300)

        } else {
            setTimeout(() => {
                $('.fc-today-button').removeClass('col-12');
            }, 300)
        }

    }
    ngOnInit() {
        this.getScreenSize();
       

    }



    ngAfterViewChecked() {
        this.calendarApi = this.calendarComponent.getApi();

        if (this.calendarApi && !this.initialized) {

            this.initialized = true;
            this.loadTutorAllEvents();

            //to add hints on buttons calendar 07-07-21
            //$('.fc-button-primary').mouseover(function () {
            //    var toolBoody = '';
            //    if (this.getAttribute('aria-label') == 'prev') {
            //        $('button.fc-prev-button').addClass('tooltips');
            //        toolBoody = '<div class="top" style="margin-left: -27px;width: 150px;"><p style="line-height:14px;">Previous Month</p><i style="left: 45%;"></i></div>';
            //        $('.fc-icon-chevron-left').append(toolBoody);
            //    }
            //});
            //$('.fc-button-primary').mouseout(function () {
            //    if (this.getAttribute('aria-label') == 'prev') {
            //        $('button.fc-prev-button').removeClass('tooltips');
            //        $('.top').remove();
            //    }
            //});

            //$('.fc-button-primary').mouseover(function () {
            //    var toolBoody = '';
            //    if (this.getAttribute('aria-label') == 'next') {
            //        $('button.fc-next-button').addClass('tooltips');
            //        toolBoody = '<div class="top" style="margin-left: -24px;width: 122px;"><p style="line-height:14px;">Next Month</p><i style="left: 50%;"></i></div>';
            //        $('.fc-icon-chevron-right').append(toolBoody);
            //    }
            //});
            //$('.fc-button-primary').mouseout(function () {
            //    if (this.getAttribute('aria-label') == 'next') {
            //        $('button.fc-next-button').removeClass('tooltips');
            //        $('.top').remove();
            //    }
            //});

            //$('.fc-scrollgrid-section-body').mouseover(function () {
            //    var tableBody = '';
            //    if (this.getAttribute('aria-label') == 'prev') {
            //        $('button.fc-prev-button').addClass('tooltips');
            //        tableBody = '<div class="top" style="margin-left: -27px;width: 150px;"><p style="line-height:12px;">Previous Month</p><i style="left: 45%;"></i></div>';
            //        $('.fc-icon-chevron-left').append(tableBody);
            //    }
            //});

        }
    }


    isMobile() { return ('ontouchstart' in document.documentElement); }

    ngOnChanges(changes: SimpleChanges) {

        if (!this.calendarApi) {
            this.changeDetectorRef.detectChanges();
            this.calendarApi = this.calendarComponent.getApi();
        }

        if (this.isMobile()) {
            this.calendarApi.changeView('timeGridDay');
        } else {
            this.calendarApi.changeView('dayGridMonth');
        }

        // Tutor changed -> Load working hours
        if (changes.tutorId && changes.tutorId.currentValue && changes.tutorId.currentValue !== changes.tutorId.previousValue) {
           
            /*this.getTutorWorkingHours();*/
            this.initializeDays();
            this.loadTutorWorkingHours().subscribe(res => {
                //this.workingHours = res ? res.workingHoursData : [];

               
                    workingHourId: this.workingHourId ?? null,
                        this.workingHours = this.workingHours.map(day => {
                            
                            const existing = res.workingHoursData.find(x => x.day === day.day);
                            if (existing) {
                                this.isTutorWorkingHoursExist = true;
                            }
                            return existing ? { ...day, ...existing } : day;
                        });
               


                this.renderAvailability();
            });
        }

        // Registered events changed
        if (changes.registerdEvents) {

            this.renderAvailability();

        }
    }

    ngAfterViewInit() {

    }
    loadTutorWorkingHours() {
    return this.tutorsService.getTutorWorkingHours(this.tutorId);
    }
    loadEvents() { }
    loadTutorAllEvents() {
        if (!this.tutorEvents) {
            return;
        }


        this.tutorEvents.map(t => {
            let d = new Date(t.date);
            let [fromHour, fromMinute] = t.fromTime.split(":");
            let [toHour, toMinute] = t.toTime.split(":");

            fromHour = parseInt(fromHour);
            fromMinute = parseInt(fromMinute);
            toHour = parseInt(toHour);
            toMinute = parseInt(toMinute);

            let event = {
                title: t.fromTime + "-" + t.toTime,
                start: d.setHours(fromHour, fromMinute, 0, 0),
                end: d.setHours(toHour, toMinute, 0, 0),
                allday: false,
                editable: false,
                custom: {
                    date: d.toISOString().slice(0, 10),
                    fromTime: t.fromTime,
                    toTime: t.toTime,
                    type: 'dateEvent'
                },
                id: t.id
            };
            this.calendarApi.addEvent(event);
        });

    }
  
    renderAvailability() {

        // Wait until working hours are loaded
        if (!this.workingHours) {
            return;
        }

        // Wait until events are available
        if (!this.registerdEvents) {
            return;
        }

        this.calendarApi.removeAllEvents();
        this.monthEvents = {};
        this.addedEvents = [];
        this.eventOnDate = {};
        this.settingCalendarBookedCount = 0;

        this.makeBookedSlotObj();

        this.registerdEvents.forEach(r => {
            this.setAvailabilityEvents(r);
        });

        setTimeout(() => {
            this.highlightWorkingDays();
        }, 0);

        this.renderComplete.emit();
    }

    onDateClick(clickedDate: any) {
        if (!this.isDateEventEditable) {
            return;
        }
        let d = new Date();
        d.setHours(0, 0, 0, 0);
        clickedDate.date.setHours(0, 0, 0, 0);

        if (d > clickedDate.date) {
            //alert('You can not add/edit event on previous dates');
            this.toastr.warning('You can not add/edit event on previous dates!');
            return;
        }
        let obj = { date: clickedDate.dateStr, type: '', fromTime: '', toTime: '', selectedWeekIndex: '' }
        this.setEventOnWeek("", -1, "", "", obj);
    }

    onEventClick(clickedEvent: any) {

        if (this.isViewOnly) {
            return;
        }
        //if (clickedEvent.event.extendedProps.custom.titleClass == 'slot-disabled') {
        if (['slot-disabled', 'ava-slot slot-active'].includes(clickedEvent.event.extendedProps.custom.titleClass)) {
            this.toastr.error('Slot already selected', 'Prohibated');
            return;
        }

        let d1 = new Date();
        let d2 = new Date(clickedEvent.event.extendedProps.custom.date);
        if (d2.getTimezoneOffset() > 0) {
            //d2.setTime(d2.getTime() + d2.getTimezoneOffset() * 60 * 1000);
            //this.toReachGmt(d2);
            this.utilities.toReachGmt(d2);
        }
        d1.setHours(0, 0, 0, 0);
        d2.setHours(0, 0, 0, 0);

        if (d1 > d2) {
            //alert('You can not add/edit event on previous dates');
            this.toastr.warning('You can not add/edit event on previous dates!');
            return;
        }

        if (!this.isDateEventEditable) {
            let currTime = new Date().getTime();
            let slotStart = new Date(clickedEvent.event.start).getTime();
            if (slotStart < currTime) {
                this.toastr.warning('You can not choose this slot', 'Past Time');
                return;
            }
            //let n = d1.getTimezoneOffset() * -1;
            //let c1: any = Math.floor(n / 60);
            //if (c1 <= -10) {
            //    c1 = Math.abs(c1);
            //} else {
            //    c1 = (c1 < 10 ? '0' : '') + Math.abs(c1);
            //}
            ////c1 = (c1 < 10 ? '0' : '') + Math.abs(c1);
            ////let offsetStr = c + ':' + n % 60;
            //let ms: any = n % 60;
            //ms = (ms < 10 ? '0' : '') + ms;

            //let offsetStr = n < 0 ? '-' : '+';
            //offsetStr += c1 + ':' + ms;

            //var offsetStr = this.getOffsetOfTimezone();
            var offsetStr = this.utilities.getOffsetOfTimezone();

            ////
            let startDate = clickedEvent.event.extendedProps.custom.date + 'T' + clickedEvent.event.extendedProps.custom.fromTime + ":00" + offsetStr;

            var checkSlot = {
                ownerId: this.ownerId,
                startDate: startDate
            }
            this.coursesService.checkSlotAvailability(checkSlot).subscribe(success => {
                if (success) {
                    this.getEventsOnSidebar.emit(clickedEvent);
                }
                else {

                    let eventObj;
                    if (clickedEvent.event.extendedProps.custom.type == 'dateEvent') {
                        eventObj = this.getSingleEvent(clickedEvent.event, 0);
                    }
                    else {
                        eventObj = this.getPatternEvent(clickedEvent.event, 0)
                    }

                    clickedEvent.event.remove();
                    this.calendarApi.addEvent(eventObj);
                    this.calendarApi.render();

                    this.toastr.warning('This slot is already selected,You can not choose this slot');
                }
            }, error => {
            });

            return;
        }

        ;
        let ev = clickedEvent.event.extendedProps.custom;
        if (ev.titleClass == 'ava-slot slot-active') {
            this.toastr.warning('You can not edit used slot!');
            return;
        }
        let addedIndex = -1;
        if (ev.type == 'weekEvent') {
            //addedIndex = this.getIndexOfRecurEvent(ev);
        } else {
            addedIndex = this.getIndexOfSingleEvent(clickedEvent.event.start)
        }

        this.setEventOnWeek("", addedIndex, ev.fromTime, ev.toTime, ev);
    }
    getSingleEvent(ev, i) {
        return {
            title: ev.title,
            start: ev.start,
            end: ev.end,
            allday: false,
            editable: false,
            id: ev.id,
            custom: {
                date: ev.extendedProps.custom.date,
                fromTime: ev.extendedProps.custom.fromTime,
                toTime: ev.extendedProps.custom.toTime,
                type: 'dateEvent',
                slotType: 2,
                serialNumber: i + 1,               // <-- ADD THIS
                titleClass: 'slot-disabled'
            }
        };
    }


    getPatternEvent(ev, i) {
        return {
            title: ev.title,
            start: ev.start,
            end: ev.end,
            allday: false,
            editable: false,
            id: ev.id,
            custom: {
                date: ev.extendedProps.custom.date,
                fromTime: ev.extendedProps.custom.fromTime,
                toTime: ev.extendedProps.custom.toTime,
                type: 'weekEvent',
                selectedWeekIndex: ev.extendedProps.custom.selectedWeekIndex,
                repeatedDays: ev.extendedProps.custom.repeatedDays,
                noOfWeek: ev.extendedProps.custom.noOfWeek,
                recurStart: ev.extendedProps.custom.recurStart,
                slotType: 0,
                serialNumber: i + 1,               // <-- ADD THIS
                titleClass: 'slot-disabled',
                originDate: ev.extendedProps.custom
            }
        };
    }
   

    getIndexOfSingleEvent(start) {
        start = start.getTime();
        let idx = this.addedEvents.findIndex((aa) => {
            let tm = new Date(aa.startTime).getTime();
            return tm == start && aa.dayOfWeek == -1
        });
        return idx;
    }


    onEventRender(info: any) {
        let title = info.el.find('.fc-title');
        title.html(title.text());
    }

    setEventOnWeek(i, addedIndex = -1, fromTime = "", toTime = "", selectedDate = { date: '', type: '', fromTime: '', toTime: '', selectedWeekIndex: '' }) {
        
        const enabledDay = this.workingHours.find(x => x.enabled);

        if (!enabledDay) {
            this.toastr.error('Tutor working hours not setup!');
            return;
        }
        const day = new Date(selectedDate.date).getDay();
        const workingDay = this.workingHours.find(x =>x.day === day && x.enabled);

        if (!workingDay) {
            this.toastr.error('Selected date is not a tutor working day.');
            return;
        }


        if (!this.isDateEventEditable) {
            return;
        }

        //this.selectedWeekIndex = i;
        //let evts = this.weekdays[this.selectedWeekIndex] ? this.weekdays[this.selectedWeekIndex].events : (this.eventOnDate[selectedDate.date] || {})

        const dialogRef = this.dialog.open(AvailabilityDialog, {
            maxWidth: '80vw',
            width: '50%',
            //height: '72%',
            panelClass: ["myClass"],
            data: {
                that: this, addedIndex: addedIndex, selectedDate: selectedDate, dialogText: "text", fromTime: fromTime, toTime: toTime, page: this.fromSettingPage,
                workingHours: this.workingHours.filter(x => x.enabled)
            }
        });
        this.loadTutorWorkingHours();
        const subscribeDialog = dialogRef.componentInstance.onSubmit.subscribe((data) => {
            
            
            this.newChange = true;
            let idx = data.addedIndex;

            this.selectedWeekIndex = data.selectedWeekIndex;
            if (this.selectedWeekIndex == -1) {
                let d = new Date(selectedDate.date);
                let id = selectedDate.date + "-" + data.fromTime + "-" + data.toTime;
                let oldId = selectedDate.date + "-" + data.oldFromTime + "-" + data.oldToTime;
                let oldEvent = this.calendarApi.getEventById(oldId);
                if (oldEvent) {
                    oldEvent.remove();
                }
                if (this.eventOnDate[selectedDate.date]) {
                    delete this.eventOnDate[selectedDate.date][data.oldFromTime + "-" + data.oldToTime];
                }

                data.startTime = new Date(selectedDate.date);
                data.endTime = new Date(selectedDate.date);

                if (data.startTime.getTimezoneOffset() > 0) {
                    //data.startTime.setTime(data.startTime.getTime() + data.startTime.getTimezoneOffset() * 60 * 1000);
                    //data.endTime.setTime(data.endTime.getTime() + data.endTime.getTimezoneOffset() * 60 * 1000);
                    //d.setTime(d.getTime() + d.getTimezoneOffset() * 60 * 1000);

                    this.utilities.toReachGmt(data.startTime);
                    this.utilities.toReachGmt(data.endTime);
                    this.utilities.toReachGmt(d);

                }

                data.startTime.setHours(data.fromHour, data.fromMinute, 0, 0)
                data.endTime.setHours(data.toHour, data.toMinute, 0, 0);

                if (data.selectedDate.type == 'weekEvent') {
                    this.storeDeletedEvent(data, d);
                }

                if (data.isDelete) {
                    if (data.selectedDate.type != 'weekEvent') {
                        this.addedEvents.splice(data.addedIndex, 1);

                    }
                    if (dialogRef) {
                        dialogRef.close();
                    }
                    return false;
                }

                this.setSingleEvent(data, selectedDate.date, dialogRef)
                return;
            }
            let x, z, recurStart: any = '';
            //if (data.oldFromTime) {
            if (idx != - 1) {

                x = new Date(this.addedEvents[idx]['startTime']);
                //x= new Date(data.recurStart);
                let currDate = new Date();
                if (x.getTime() < currDate.getTime()) { //Recur start less than current date than keep old date event
                    for (var kk = x; kk < currDate; kk.setDate(kk.getDate() + 7)) {

                        let startTime = new Date(kk);
                        let endTime = new Date(kk);
                        startTime.setHours(data.fromHour, data.fromMinute, 0, 0)
                        endTime.setHours(data.toHour, data.toMinute, 0, 0);

                        /* by bharat: ignore if series start before current time */
                        if (startTime.getTime() < currDate.getTime()) {
                            continue;
                        }

                        /*data.startTime = startTime;*/
                        let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
                        let obj = {
                            "title": data.fromTime + "-" + data.toTime,
                            "tutorId": this.tutorId,
                            "dayOfWeek": -1,
                            "specificDate": this.getEventTime(startTime),
                            "startTime": this.getEventTime(startTime),
                            "endTime": this.getEventTime(endTime),
                            "slotType": 2,
                            "slotDescription": "Past date in seires converted to single",
                            "timeZoneDiff": currentTimeZone,
                            "currentZoneDiff": stDateTimeZone
                        }

                        this.addedEvents.push(obj);
                        data.noOfWeek = data.noOfWeek - 1;
                    }
                    x = new Date();
                }
            } else {
                x = new Date(data.selectedDate.date);
            }
            if (x.getTimezoneOffset() > 0) {

                this.utilities.toReachGmt(x);
            }
            data.selectedWeekIndex = parseInt(data.selectedWeekIndex);
            if (x.getDay() != data.selectedWeekIndex) {
                x.setDate(x.getDate() + (data.selectedWeekIndex + 7 - x.getDay()) % 7);
            }
            z = new Date();
            let duration = data.noOfWeek * 7;
            z.setTime(x.getTime() + (duration * 24 * 60 * 60 * 1000))
            z.setHours(data.fromHour, data.fromMinute, 0, 0)
            let startTime = new Date(x);
            let endTime = new Date(z);
            startTime.setHours(data.fromHour, data.fromMinute, 0, 0)
            endTime.setHours(data.toHour, data.toMinute, 0, 0);
            let excludeDates = [];
            if (data.oldFromTime) {
                excludeDates = this.getExcludedDatePattern(data, startTime, endTime);
            }
            if (data.excludedDatesInPattern) {
                data.excludedDatesInPattern.map((dm) => {
                    excludeDates.push(dm);
                    this.storeDeletedEventInPattern(data, dm, 'notDelete');
                });
            }

            if (!recurStart) {
                recurStart = new Date(x);
            }
            data.recurStart = recurStart;
            data.startTime = startTime;
            data.endTime = endTime;

            let dateOffset = 24 * 60 * 60 * 1000 * 7; //substract 7 days from endtime to get series enddate
            let edt = new Date(data.endTime);
            edt.setTime(edt.getTime() - dateOffset);

            let sdDateTimeZone = data.startTime.getTimezoneOffset();
            let edDateTimeZone = edt.getTimezoneOffset();
            //If DST Applicable on current timezone then splite the series
            if (this.utilities.isDSTCheck() && data.oldFromTime == '') {
                //Here DST overlapping is detcted then split this in to separate event
                let lastIndex = 0;
                let splitEventArray = [];
                let obj1 = Object.assign({}, data)
                splitEventArray.push(obj1);
                let currentNoOfWeek = data.noOfWeek;
                splitEventArray[lastIndex]['noOfWeek'] = 0;
                let lastTimeZone = sdDateTimeZone;
                for (var i = 0; i < currentNoOfWeek; i++) {
                    let calcDate = new Date(data.startTime);
                    calcDate.setTime(calcDate.getTime() + 7 * i * 60 * 60 * 1000 * 24);
                    if (lastTimeZone != calcDate.getTimezoneOffset()) {
                        lastIndex = lastIndex + 1;
                        let obj2 = Object.assign({}, data)
                        splitEventArray.push(obj2);
                        calcDate.setHours(data.fromHour, data.fromMinute, 0, 0);
                        splitEventArray[lastIndex]['startTime'] = calcDate;
                        splitEventArray[lastIndex]['noOfWeek'] = 1;
                        lastTimeZone = calcDate.getTimezoneOffset();
                    }
                    else {
                        let edTime = new Date(calcDate);
                        edTime.setHours(data.toHour, data.toMinute, 0, 0);
                        splitEventArray[lastIndex]['endTime'] = edTime;
                        splitEventArray[lastIndex]['noOfWeek'] += 1;
                    }
                }
                splitEventArray.map(s => {
                    let endT = new Date();
                    endT.setTime(s.startTime.getTime() + (s.noOfWeek * 7 * 24 * 60 * 60 * 1000))
                    endT.setHours(data.toHour, data.toMinute, 0, 0);
                    this.setPatternEvent(s.startTime, endT, excludeDates, s, dialogRef);
                })

            } else {
                this.setPatternEvent(x, z, excludeDates, data, dialogRef)
            }
        });
    }

    storeDeletedEvent(data, d) {
        
        let startTime = new Date(data.selectedDate.date + "T" + data.oldFromTime);
        let endTime = new Date(data.selectedDate.date + "T" + data.oldToTime);
        let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
        this.deletedEvents.push({
            "title": data.oldFromTime + "-" + data.oldToTime,
            "tutorId": this.tutorId,
            "dayOfWeek": -1,
            "specificDate": d.toISOString(),
            "startTime": this.getEventTime(startTime),
            "endTime": this.getEventTime(endTime),
            "slotType": 1,
            "timeZoneDiff": currentTimeZone,
            "currentZoneDiff": stDateTimeZone,
            "slotDescription": "Delete single event from series"
        });
    }

    storeDeletedEventInPattern(data, date, action = '', event = '') {
        //if (!data.isDelete) {
        //    return;
        //}
        //let id = date + "-" + data.fromTime + "-" + data.toTime;
        //let stTime = date + "T" + data.fromTime + ":00";
        //let edTime = date + "T" + data.toTime + ":00"
        //let startTime = new Date(stTime);
        //let endTime = new Date(edTime);

        ////let idx = this.deletedEvents.findIndex(de=>{
        ////    return de.startTime==stTime && de.endTime==edTime;
        ////});

        ////if(idx!=-1){
        ////    return; //Means Delete already there
        ////}
        //let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
        //console.log('Pattern Deleted event', stDateTimeZone, currentTimeZone)
        //console.log(data);
        //this.deletedEvents.push({
        //    "title": data.fromTime + "-" + data.toTime,
        //    "tutorId": this.tutorId,
        //    "dayOfWeek": -1,
        //    "specificDate": new Date(date).toISOString(),
        //    "startTime": this.getEventTime(startTime),
        //    "endTime": this.getEventTime(endTime),
        //    "slotType": 1,
        //    "timeZoneDiff": currentTimeZone,
        //    "currentZoneDiff": stDateTimeZone,
        //    "slotDescription": "Test Put Method"
        //});
        ////if (event) {
        ////    this.convertOrignalTime(data.startTime, event);
        ////    this.convertCurrentTimeZone(data.startTime, event);
        ////}
        //if (this.eventOnDate[date] && this.eventOnDate[date][data.title] && action == '') {
        //    delete this.eventOnDate[date][data.title];
        //}
        //if (this.calendarApi.getEventById(id) && action == '') {
        //    this.calendarApi.getEventById(id).remove();

        //}
    }

    getExcludedDatePattern(data, startTime, endTime) {
        let st = new Date(startTime).getTime();
        let et = new Date(endTime).getTime();
        let exDates = [];
        let remIndex = [];
        for (let i = 0; i < this.deletedEvents.length; i++) {
            let item = this.deletedEvents[i];
            let tt = new Date(item.startTime).getTime();
            if (item.title == data.oldFromTime + "-" + data.oldToTime && st <= tt && et >= tt) {
                if (data.isDelete) {
                    remIndex.push(i);
                } else {
                    exDates.push(item.startTime.split("T")[0]);
                    this.deletedEvents[i].startTime = this.deletedEvents[i].startTime.replace(data.oldFromTime, data.fromTime);
                    this.deletedEvents[i].title = data.fromTime + "-" + data.toTime;
                }
            }
        }

        for (let j = remIndex.length - 1; j >= 0; j--) {
            this.deletedEvents.splice(this.deletedEvents[j], 1);
        }

        return exDates;
    }

    setPatternEvent(x, z, excludeDates, data, dialogRef = null) {
        let promises = [];
        let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
        if (!data.isDelete) {

            if (data.addedIndex > -1) {
                this.addedEvents[data.addedIndex]['title'] = data.fromTime + "-" + data.toTime;
                this.addedEvents[data.addedIndex]['tutorId'] = this.tutorId;
                this.addedEvents[data.addedIndex]['dayOfWeek'] = data.selectedWeekIndex;
                this.addedEvents[data.addedIndex]['startTime'] = this.getEventTime(data.startTime);
                this.addedEvents[data.addedIndex]['endTime'] = this.getEventTime(data.endTime);
                this.addedEvents[data.addedIndex]['slotType'] = 0;
                this.addedEvents[data.addedIndex]['slotDescription'] = "Event Update";
                this.addedEvents[data.addedIndex]['noOfWeek'] = data.noOfWeek;
                this.addedEvents[data.addedIndex]['repeatedSlot'] = data.repeatedDays.join(',');

            } else {

                this.addedEvents.push({
                    "title": data.fromTime + "-" + data.toTime,
                    "tutorId": this.tutorId,
                    "dayOfWeek": data.selectedWeekIndex,
                    "startTime": this.getEventTime(data.startTime),
                    "endTime": this.getEventTime(data.endTime),
                    "slotType": 0,
                    "slotDescription": "Event Add",
                    "noOfWeek": data.noOfWeek,
                    "repeatedSlot": data.repeatedDays.join(','),
                    "originDate": data.originDate ? data.originDate : data.selectedDate.date,
                    // "timeZoneDiff": data.hasOwnProperty('timeZoneDiff')? data.timeZoneDiff : this.utilities.getOffset(),
                    // "currentZoneDiff": this.utilities.getOffset()
                    "timeZoneDiff": currentTimeZone,
                    "currentZoneDiff": stDateTimeZone

                });


            }
        } else {
            this.addedEvents.splice(data.addedIndex, 1);

        }

        const pad = n => n < 10 ? '0' + n : n;
        let currUnixTime = new Date().getTime();

        // Check tutor working hours
        if (!this.validatePatternEvents(x, z, data)) {
            this.addedEvents = [];
            return false;
        }

        for (let d = x; d < z; d.setDate(d.getDate() + 7)) {
            let dt = d.getFullYear() + "-" + pad(d.getMonth() + 1) + "-" + pad(d.getDate());
            if (excludeDates.includes(dt)) {
                continue;
            }

            /*  if (data.intialRender) {*/
            let currentTimeZone = this.utilities.getOffsetOfTimezone();
            let d2 = new Date(dt + 'T' + data.toTime + ':00') // + currentTimeZone);
            if (d2.getTime() < currUnixTime) {
                continue;
            }
            //}

            this.setWeekEvent(d, data);
        }
       
        this.calendarApi.render();
        
        if (dialogRef) {
            dialogRef.close();
            if (this.saveAvailability) {
                this.saveAvailability();
            }
        }
    }
    setSingleEvent(data, date, dialogRef = null, titleClass = '') {

        let eventIndex;
        if (!data.hasOwnProperty('addedIndex')) {
            eventIndex = -1;
        }
        else {
            eventIndex = data.addedIndex;
        }
        let fromTime = data.fromTime;
        let toTime = data.toTime;
        let startTime = data.startTime;
        let endTime = data.endTime;
        let idx = (eventIndex >= 0) ? data.addedIndex : -1;
        let d = new Date(date);
        const pad = n => n < 10 ? '0' + n : n;
        date = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate())

        //  d.setTime(d.getTime() + d.getTimezoneOffset() * 60 * 1000);
        let id = date + "-" + data.fromTime + "-" + data.toTime;
        let serialNumber = 0;
        if (!titleClass) {
            titleClass = this.checkBookedSlot(date, data.fromTime);
            debugger;
        } else {
            if (!data.isDelete) {
                this.storeDeletedEventInPattern(data, date);
            }
            fromTime = data.oldFromTime;
            toTime = data.oldToTime;
            startTime = new Date(date + 'T' + fromTime);
            //endTime = new Date(d + 'T' + endTime);
            endTime = new Date(date + 'T' + toTime);
            id = date + "-" + data.oldFromTime + "-" + data.oldToTime;
        }
        if (data.serialNumber) {
            serialNumber = data.serialNumber;
        }
        else if (titleClass == 'ava-slot slot-active' && this.isBookedSlotVisible) {
            ++this.settingCalendarBookedCount;
            serialNumber = this.settingCalendarBookedCount;
        }

        let event = {
            title: fromTime + "-" + toTime,
            start: startTime,
            end: endTime,
            allday: false,
            editable: false,
            custom: {
                date: date,
                fromTime: fromTime,
                toTime: toTime,
                type: 'dateEvent',
                slotType: 2,
                titleClass: titleClass,
                serialNumber: serialNumber,
            },
            id: id
        };

        // Validate tutor working hours BEFORE adding event anywhere
        if (!this.validateSingleEvent(startTime, endTime, data.hasOwnProperty('isNewEvent'))) {
            return;
        }


        if (!this.eventOnDate[date]) {
            this.eventOnDate[date] = {};
            this.eventOnDate[date][event.title] = {
                from_time: fromTime,
                to_time: toTime
            };;
        } else {
            this.eventOnDate[date][event.title] = {
                from_time: fromTime,
                to_time: toTime
            };;
        }
        let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
        if (idx > -1 && data.selectedDate.type == 'dateEvent') {
            this.addedEvents[idx] = {
                "title": fromTime + "-" + toTime,
                "tutorId": this.tutorId,
                "dayOfWeek": -1,
                "specificDate": d.toISOString(),
                "startTime": this.getEventTime(startTime),
                "endTime": this.getEventTime(endTime),
                "slotType": 2,
                "slotDescription": "Single Event Update",
                "timeZoneDiff": currentTimeZone,
                "currentZoneDiff": stDateTimeZone
            }
        } else {
            this.addedEvents.push({
                "title": fromTime + "-" + toTime,
                "tutorId": this.tutorId,
                "dayOfWeek": -1,
                "specificDate": d.toISOString(),
                "startTime": this.getEventTime(startTime),
                "endTime": this.getEventTime(endTime),
                "slotType": 2,
                "slotDescription": "Single Event Add",
                /*"currentZoneDiff": this.utilities.getOffset()*/
                /*"timeZoneDiff": data.hasOwnProperty('timeZoneDiff') ? data.timeZoneDiff : this.utilities.getOffset(),*/
                "timeZoneDiff": currentTimeZone,
                "currentZoneDiff": stDateTimeZone
            });
        }

        if (titleClass) {
            let currEvent = this.calendarApi.getEventById(id);
            if (currEvent) {
                currEvent.remove();
            }
            this.calendarApi.addEvent(event);
            this.calendarApi.render();
        }
        if (dialogRef) {
            dialogRef.close();
            if (this.saveAvailability) {
                this.saveAvailability();
            }
        }
    }

    setWeekEvent(d, data) {




        let originDate;
        //this.utilities.toReachGmt(d);
        //let date = d.toISOString().slice(0, 10);
        let date = this.utilities.getDate(d);

        let titleClass = this.checkBookedSlot(date, data.fromTime);

        let id = date + "-" + data.fromTime + "-" + data.toTime;
        let oldId = date + "-" + data.oldFromTime + "-" + data.oldToTime;
        let oldEvent = this.calendarApi.getEventById(oldId);
        if (oldEvent) {
            if (oldEvent.extendedProps.custom.type != 'dateEvent') {
                originDate = oldEvent.extendedProps.custom.originDate;
                oldEvent.remove();
            }
        } else {
            originDate = data.originDate ? data.originDate : data.selectedDate.date;
        }

        if (this.eventOnDate[date] && titleClass == 'ava-slot') {
            if (oldEvent && oldEvent.extendedProps.custom.type != 'dateEvent') {
                delete this.eventOnDate[date][data.oldFromTime + "-" + data.oldToTime];
            }
        }

        //if (oldEvent && oldEvent.extendedProps.custom.titleClass == 'ava-slot slot-active' && data.isDelete)
        //if (!data.intialRender && oldEvent && oldEvent.extendedProps.custom.titleClass == 'ava-slot slot-active'){
        if (!data.intialRender && oldEvent && ['ava-slot slot-active', 'slot-disabled'].includes(oldEvent.extendedProps.custom.titleClass)) {
            data.startTime = new Date(date + 'T' + data.fromTime)
            data.endTime = new Date(date + 'T' + data.toTime);

            let adIndex = this.getIndexOfSingleEvent(oldEvent.start);

            let currDate = new Date();
            if (data.startTime.getTime() >= currDate.getTime() && adIndex == -1) {
                data.serialNumber = oldEvent.extendedProps.custom.serialNumber;
                this.setSingleEvent(data, date, null, oldEvent.extendedProps.custom.titleClass);
            }

            let tt = data.fromTime + "-" + data.toTime;

            if (!this.eventOnDate[date]) {
                this.eventOnDate[date] = {};
                this.eventOnDate[date][tt] = {
                    from_time: data.fromTime,
                    to_time: data.toTime
                };
            } else {
                this.eventOnDate[date][tt] = {
                    from_time: data.fromTime,
                    to_time: data.toTime
                };
            }

            return;
        }
        if (data.isDelete) {
            return;
        }

        let event = {
            title: data.fromTime + "-" + data.toTime,
            start: d.setHours(data.fromHour, data.fromMinute, 0, 0),
            end: d.setHours(data.toHour, data.toMinute, 0, 0),
            allday: false,
            editable: false,
            id: id,
            custom: {
                date: date,
                fromTime: data.fromTime,
                toTime: data.toTime,
                type: 'weekEvent',
                selectedWeekIndex: data.selectedWeekIndex,
                repeatedDays: data.repeatedDays,
                noOfWeek: data.noOfWeek,
                recurStart: data.recurStart,
                slotType: 0,
                titleClass: titleClass,
                serialNumber: (titleClass == 'ava-slot slot-active' && this.isBookedSlotVisible) ? ++this.settingCalendarBookedCount : 0,
                originDate: originDate
            }
        };
        if (!this.eventOnDate[date]) {
            this.eventOnDate[date] = {};
            this.eventOnDate[date][event.title] = {
                from_time: data.fromTime,
                to_time: data.toTime
            };
        } else {
            this.eventOnDate[date][event.title] = {
                from_time: data.fromTime,
                to_time: data.toTime
            };
        }
        if (titleClass) {
            let currEvent = this.calendarApi.getEventById(id);
            if (currEvent) {
                currEvent.remove();
            }

            let md = new Date(date);
            const monthNames = { "January": '01', "February": '02', "March": '03', "April": '04', "May": '05', "June": '06', "July": '07', "August": '08', "September": '09', "October": '10', "November": '11', "December": '12' };
            let [currMonthName, currYear] = this.calendarApi.currentData.viewTitle.split(' ');
            let newDt = date.split('-');
            newDt.pop();
            let monthDt = newDt.join('-');
            /*let monthDt = [md.getFullYear(), ('0' + (md.getMonth() + 1)).slice(-2)].join('-');*/
            /*let md1 = new Date();*/
            /*let monthDt1 = [md.getFullYear(), ('0' + (md.getMonth() + 1)).slice(-2)].join('-');*/
            let monthDt1 = currYear + '-' + monthNames[currMonthName];
            if (date.includes(monthDt1)) {
                this.calendarApi.addEvent(event);
            }
            else {
                if (!this.monthEvents[monthDt]) {
                    this.monthEvents[monthDt] = {visited: false,events: []};
                }

                const exists = this.monthEvents[monthDt].events.some(e => e.id === event.id);

                if (!exists) {
                    this.monthEvents[monthDt].events.push(event);
                }

            }
        }
    }

    getEventTime(d) {
        
        let timeZoneStirng = this.utilities.getOffsetOfTimezone();
        const pad = n => n < 10 ? '0' + n : n;
        return d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes()) + ':'
            + pad(d.getSeconds())

    }

    setAvailabilityEvents(event) {


        let slotType = {
            'Pattern': 0,
            'Deleted': 1,
            'Added': 2
        }
        const pad = n => n < 10 ? '0' + n : n;
        let daysObj = {
            'Sunday': 0,
            'Monday': 1,
            'Tuesday': 2,
            'Wednesday': 3,
            'Thursday': 4,
            'Friday': 5,
            'Saturday': 6
        }
        let weekDayIndex = daysObj[event.dayOfWeek] >= 0 ? daysObj[event.dayOfWeek] : -1;
        let dataObj;
        if (event.dayOfWeek == -1) {
            let startTime = new Date(event.startTime);
            let endTime = new Date(event.endTime);
            //let actTimeZone = ((event.timeZoneDiff - event.currentZoneDiff) * 60);
            //startTime.setTime(startTime.getTime() + (actTimeZone * 60000));
            //endTime.setTime(endTime.getTime() + (actTimeZone * 60000));

            //let currentTimeZone = new Date().getTimezoneOffset() * (-1);
            //let timeZone = currentTimeZone - (event.timeZoneDiff * 60);
            ////let timeZone = 0;
            //startTime.setTime(startTime.getTime() + (timeZone * 60000));
            //endTime.setTime(endTime.getTime() + (timeZone * 60000));

            this.convertOrignalTime(startTime, event);
            this.convertOrignalTime(endTime, event);
            this.adjustTimeZone(startTime, event);
            this.convertCurrentTimeZone(startTime, event);
            this.convertCurrentTimeZone(endTime, event);

            let fromTime = pad(startTime.getHours()) + ":" + pad(startTime.getMinutes());
            let toTime = pad(endTime.getHours()) + ":" + pad(endTime.getMinutes());

            let data = {
                fromTime: fromTime,
                toTime: toTime,
                startTime: startTime,
                endTime: endTime,
                timeZoneDiff: event.timeZoneDiff
            }
            //let dt = event.startTime.split("T")[0];
            let dt = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate())
            if (slotType[event.slotType] == 1) {

                //this.storeDeletedEventInPattern(data, dt,'', event)
                this.deleteSingleEventForPattern(data, dt);
                return;
            } else {

                this.setSingleEvent(data, dt, null)
            }
        }
        else {

            let stdate = event.startTime;
            let x = new Date(stdate);
            //if (x.getDay() != weekDayIndex) {
            //    x.setDate(x.getDate() + (weekDayIndex + 7 - x.getDay()) % 7);
            //}
            let recurStart = new Date(x);
            let duration = event.noOfWeek * 7;
            var z = new Date();
            z.setTime(x.getTime() + (duration * 24 * 60 * 60 * 1000))
            let startTime = new Date(event.startTime);
            let endTime = new Date(event.endTime);

            //let dateTimeZone = this.getTimeZoneOfDate(event.startTime);
            //let currentTimeZone = new Date().getTimezoneOffset() * (-1);
            //let timeZone = currentTimeZone - (event.timeZoneDiff * 60);
            //let actualTimeZone = (event.timeZoneDiff * 60) - dateTimeZone
            //startTime.setTime(startTime.getTime() + (timeZone * 60000) + (actualTimeZone * 60000));
            //endTime.setTime(endTime.getTime() + (timeZone * 60000) + (actualTimeZone * 60000));


            //let actTimeZone = ((event.timeZoneDiff - event.currentZoneDiff) * 60);
            //startTime.setTime(startTime.getTime() + (actTimeZone * 60000));
            //endTime.setTime(endTime.getTime() + (actTimeZone * 60000));
            //let currentTimeZone = new Date().getTimezoneOffset() * (-1);
            //let timeZone = currentTimeZone - (event.timeZoneDiff *60);
            //startTime.setTime(startTime.getTime() + (timeZone * 60000));
            //endTime.setTime(endTime.getTime() + (timeZone * 60000));

            this.convertOrignalTime(startTime, event);
            this.convertOrignalTime(endTime, event);
            this.convertOrignalTime(x, event);
            this.convertOrignalTime(z, event);



            this.adjustTimeZone(startTime, event);

            this.convertCurrentTimeZone(startTime, event);
            this.convertCurrentTimeZone(endTime, event);
            this.convertCurrentTimeZone(x, event);
            this.convertCurrentTimeZone(z, event);


            let excludeDates = [];
            let fromHour = startTime.getHours();
            let fromMinute = startTime.getMinutes();
            let toHour = endTime.getHours();
            let toMinute = endTime.getMinutes();

            let fromTime = pad(fromHour) + ":" + pad(fromMinute);
            let toTime = pad(toHour) + ":" + pad(toMinute);
            if (weekDayIndex == 5) {

            }



            let dt = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate())

            let data = {
                startTime: startTime,
                endTime: endTime,
                fromTime: fromTime,
                toTime: toTime,
                fromHour: fromHour,
                toHour: toHour,
                fromMinute: fromMinute,
                toMinute: toMinute,
                selectedWeekIndex: weekDayIndex,
                noOfWeek: event.noOfWeek,
                repeatedDays: event.repeatedSlot ? event.repeatedSlot.split(',') : [],
                recurStart: recurStart,
                originDate: event.originDate ? event.originDate : dt,
                intialRender: true,
                timeZoneDiff: event.timeZoneDiff
            }
            this.setPatternEvent(x, z, excludeDates, data);
        }
    }

    adjustTimeZone(startTime, event) {
        if (this.utilities.isDST(startTime) === false && this.utilities.isDST(new Date()) === true) {
            event.timeZoneDiff = event.timeZoneDiff + 1;
        }
        if (this.utilities.isDST(startTime) === true && this.utilities.isDST(new Date()) === false) {
            event.timeZoneDiff = event.timeZoneDiff - 1;
        }
    }
    convertOrignalTime(dt, event) {
        let actTimeZone = ((event.timeZoneDiff - event.currentZoneDiff) * 60);
        dt.setTime(dt.getTime() + (actTimeZone * 60000));
    }
    convertCurrentTimeZone(dt, event) {

        let currentTimeZone = new Date().getTimezoneOffset() * (-1);
        let timeZone = currentTimeZone - (event.timeZoneDiff * 60);
        //let timeZone = 0;
        dt.setTime(dt.getTime() + (timeZone * 60000));
        //this.adjustDST(dt);
    }



    showInformation() {
        const dialogRef = this.dialog.open(TutorInfoDialogComponent, {
            maxWidth: '46vw',
            panelClass: ["myInfoClass"],
            data: { type: 'CAL', page: this.fromSettingPage }
        });
    }
    showHoursInformation() {
        return;
    }

    getBookEventTime(d) {
        const pad = n => n < 10 ? '0' + n : n;
        return d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes())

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
    makeBookedSlotObj() {
        let startTime;
        this.bookedSlotObj = {};
        if (this.bookedSlot) {
            this.bookedSlot.map(b => {
                let timeZoneDiff = 0;
                //let dateTimeZone = this.getTimeZoneOfDate(b.startDate);

                let stLength = b.startDate.length;
                let stDateStr = b.startDate.substring(0, stLength - 6);
                let currTimeZone = this.utilities.getOffset() * 60;
                let dateTimeZone = this.utilities.getTimeZoneOfDate(b.startDate);
                let stDate = new Date(stDateStr);

                stDate.setTime(stDate.getTime() + ((currTimeZone - dateTimeZone) * 60000));
                this.utilities.adjustDST(stDate);
                //let oldStartDate = new Date(b.startDate);
                /*let timeZone = currentTimeZone - (timeZoneDiff * 60);*/
                /*oldStartDate.setTime(oldStartDate.getTime() - (dateTimeZone * 60000));*/
                let currentTimeZone = new Date().getTimezoneOffset() * (-1)
                /*oldStartDate.setTime(oldStartDate.getTime() + (currentTimeZone * 60000));*/
                //startTime = this.getBookEventTime(oldStartDate);
                startTime = this.getBookEventTime(stDate);

                if (!this.bookedSlotObj[startTime]) {
                    this.bookedSlotObj[startTime] = {};
                }
                this.bookedSlotObj[startTime][b.courseId] = 1;
            });
        }


    }

    checkBookedSlot(dt, fromTime) {
        //
        let titleClass = 'ava-slot';
        let date = dt + 'T' + fromTime;
        if (this.bookedSlot) {
            if (this.bookedSlotObj[date]) {
                titleClass = (this.bookedSlotObj[date][this.courseId] || this.isBookedSlotVisible) ? "ava-slot slot-active" : "slot-disabled";
            } else {
                titleClass = 'ava-slot';
            }
        }
        return titleClass;
    }


    changeMonthNext() {
        let calendarApi = this.calendarComponent.getApi();
        let d = new Date(calendarApi.getDate());
        d.setMonth(d.getMonth() + 1);
        calendarApi.gotoDate(d.toISOString().split("T")[0]); // call a method on the Calendar object
    }
    changeMonthPre() {
        let calendarApi = this.calendarComponent.getApi();
        let d = new Date(calendarApi.getDate());
        d.setMonth(d.getMonth() - 1);
        calendarApi.gotoDate(d.toISOString().split("T")[0]); // call a method on the Calendar object
    }

    deleteSingleEventForPattern(data, date) {
        
        let id = date + "-" + data.fromTime + "-" + data.toTime;
        if (this.calendarApi.getEventById(id)) {
            this.calendarApi.getEventById(id).remove();
        }
        let [stDateTimeZone, currentTimeZone] = this.utilities.getTimeZoneOffsetAddedEvent(data);
        this.deletedEvents.push({
            "title": data.fromTime + "-" + data.toTime,
            "tutorId": this.tutorId,
            "dayOfWeek": -1,
            "startTime": this.getEventTime(data.startTime),
            "endTime": this.getEventTime(data.endTime),
            "slotType": 1,
            "slotDescription": "Event Delete",
            "noOfWeek": 0,
            "repeatedSlot": '',
            "originDate": '',
            // "timeZoneDiff": data.hasOwnProperty('timeZoneDiff')? data.timeZoneDiff : this.utilities.getOffset(),
            // "currentZoneDiff": this.utilities.getOffset()
            "timeZoneDiff": currentTimeZone,
            "currentZoneDiff": stDateTimeZone

        });
    }

    //This are the new implimentation by bharat for checking tutor working hours before generate event on calender
    saveAvailabilityClick() {
        if (this.saveAvailability) {
            this.saveAvailability();
        }
    }
    private timeToMinutes(time: string): number {
        const t = time.split(':');
        return Number(t[0]) * 60 + Number(t[1]);
    }
    private isWithinWorkingHours(start: Date, end: Date): boolean {
        
        if (!this.workingHours) {
            return false;
        }
        const day = start.getDay();

        //if (this.isTutorWorkingHoursExist && this.workingHours.find(x => x.day === day && !x.enabled))
        //    return true;

        const dayData = this.workingHours.find(x => x.day === day && x.enabled);

        if (!dayData)
            return false;

        const startMinute = start.getHours() * 60 + start.getMinutes();

        const endMinute = end.getHours() * 60 + end.getMinutes();

        for (const slot of dayData.slots) {
            const slotStart = this.timeToMinutes(slot.startTime);
            const slotEnd = this.timeToMinutes(slot.endTime);
            if (startMinute >= slotStart && endMinute <= slotEnd)
                return true;
        }

        return false;
    }
    private validateSingleEvent(startTime: Date, endTime: Date, isNewEvent = false): boolean {
        debugger;
        const now = new Date();
        // Block any past slot
        if (startTime.getTime() <= now.getTime() && isNewEvent) {
            this.toastr.warning('You cannot create a slot in the past.');
            return false;
        }

        if (this.isTutorWorkingHoursExist) {
            if (!this.isWithinWorkingHours(startTime, endTime)) {
                this.toastr.error('Selected time is outside tutor working hours.');
                return false;
            }
        }
        return true;
    }
    private validatePatternEvents(x: Date, z: Date, data: any): boolean {
        
        if (this.isTutorWorkingHoursExist) {
            const invalidDates: string[] = [];

            for (let d = new Date(x); d < z; d.setDate(d.getDate() + 7)) {
                const start = new Date(d);
                start.setHours(data.fromHour, data.fromMinute, 0, 0);
                const end = new Date(d);
                end.setHours(data.toHour, data.toMinute, 0, 0);
                if (!this.isWithinWorkingHours(start, end)) {
                    invalidDates.push(this.datePipe.transform(start, 'dd MMM yyyy')!);
                }
            }

            if (invalidDates.length > 0) {
                this.toastr.error(`The selected recurring availability is outside your working hours on: ${invalidDates.join(', ')}`);
                return false;
            }
        }

        return true;
    }

    /* Tutor Working Hours Start*/
    initializeDays() {

        this.workingHours = [
            { day: 0, shortName: 'S', dayName: 'Sunday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 1, shortName: 'M', dayName: 'Monday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 2, shortName: 'T', dayName: 'Tuesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 3, shortName: 'W', dayName: 'Wednesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 4, shortName: 'T', dayName: 'Thursday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 5, shortName: 'F', dayName: 'Friday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 6, shortName: 'S', dayName: 'Saturday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            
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
        if (!this.workingHours) {
            return;
        }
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
            this.renderAvailability();
        });
    }
   
    /* Tutor Working Hours End*/
}