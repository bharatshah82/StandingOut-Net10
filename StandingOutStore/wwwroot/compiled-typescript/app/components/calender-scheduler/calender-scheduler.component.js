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
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
    var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g;
    return g = { next: verb(0), "throw": verb(1), "return": verb(2) }, typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
    function verb(n) { return function (v) { return step([n, v]); }; }
    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (_) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0: case 1: t = op; break;
                case 4: _.label++; return { value: op[1], done: false };
                case 5: _.label++; y = op[1]; op = [0]; continue;
                case 7: op = _.ops.pop(); _.trys.pop(); continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                    if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                    if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                    if (t[2]) _.ops.pop();
                    _.trys.pop(); continue;
            }
            op = body.call(thisArg, _);
        } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
        if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
    }
};
var __spreadArray = (this && this.__spreadArray) || function (to, from) {
    for (var i = 0, il = from.length, j = to.length; i < il; i++, j++)
        to[j] = from[i];
    return to;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.CalenderSchedulerComponent = void 0;
var core_1 = require("@angular/core");
var angular_1 = require("@fullcalendar/angular");
var daygrid_1 = require("@fullcalendar/daygrid");
var timegrid_1 = require("@fullcalendar/timegrid");
var interaction_1 = require("@fullcalendar/interaction");
var dialog_1 = require("@angular/material/dialog");
var availability_dialog_1 = require("./availability-dialog");
var tutor_info_dialog_component_1 = require("../tutor/tutors-index/tutor-info-dialog.component");
var ngx_toastr_1 = require("ngx-toastr");
var services_1 = require("../../services");
var helpers_1 = require("../../helpers");
var common_1 = require("@angular/common");
var CalenderSchedulerComponent = /** @class */ (function () {
    function CalenderSchedulerComponent(dialog, changeDetectorRef, toastr, coursesService, utilities, tutorsService, datePipe) {
        var _this = this;
        this.dialog = dialog;
        this.changeDetectorRef = changeDetectorRef;
        this.toastr = toastr;
        this.coursesService = coursesService;
        this.utilities = utilities;
        this.tutorsService = tutorsService;
        this.datePipe = datePipe;
        this.isWorkingHoursVisible = false;
        this.isWeekVisible = true;
        this.isViewOnly = false;
        this.isDateEventEditable = true;
        this.isBookedSlotVisible = false;
        this.showAvailabilityPopup = true;
        this.getEventsOnSidebar = new core_1.EventEmitter();
        this.renderComplete = new core_1.EventEmitter();
        this.fromSettingPage = false;
        this.workingHourId = '';
        this.workingHours = null;
        this.isTutorWorkingHoursExist = false;
        /*workingHours: WorkingHour[] = [];*/
        this.addedEvents = [];
        this.newChange = false;
        this.deletedEvents = [];
        this.eventOnDate = {};
        this.bookedSlotObj = {};
        this.clickedEvent = [];
        this.monthEvents = {};
        this.settingCalendarBookedCount = 0;
        this.calendarOptions = {
            initialView: 'dayGridMonth',
            editable: true,
            headerToolbar: {
                left: 'prev,title,next today',
                center: '',
                right: '',
            },
            customButtons: {
                next: {
                    text: 'next',
                    click: function (e) { return __awaiter(_this, void 0, void 0, function () {
                        var calendarSerialNumber;
                        var _this = this;
                        return __generator(this, function (_a) {
                            $('#slot-loding').show();
                            this.calendarComponent.getApi().next();
                            calendarSerialNumber = localStorage.getItem('calendarSerialNumbar');
                            if (calendarSerialNumber) {
                                calendarSerialNumber = JSON.parse(calendarSerialNumber);
                            }
                            else {
                                calendarSerialNumber = {};
                            }
                            setTimeout(function () { return __awaiter(_this, void 0, void 0, function () {
                                var nextDate, monthDt, promises;
                                var _this = this;
                                return __generator(this, function (_a) {
                                    switch (_a.label) {
                                        case 0:
                                            nextDate = this.calendarComponent.getApi().getDate();
                                            monthDt = [nextDate.getFullYear(), ('0' + (nextDate.getMonth() + 1)).slice(-2)].join('-');
                                            if (!(this.monthEvents[monthDt] && this.monthEvents[monthDt].visited == false)) return [3 /*break*/, 2];
                                            this.monthEvents[monthDt].visited = true;
                                            promises = this.monthEvents[monthDt]['events'].map(function (event) { return __awaiter(_this, void 0, void 0, function () { return __generator(this, function (_a) {
                                                switch (_a.label) {
                                                    case 0: return [4 /*yield*/, this.addEvent(event, calendarSerialNumber)];
                                                    case 1:
                                                        _a.sent();
                                                        return [2 /*return*/];
                                                }
                                            }); }); });
                                            return [4 /*yield*/, Promise.all(promises)];
                                        case 1:
                                            _a.sent();
                                            this.calendarApi.render();
                                            _a.label = 2;
                                        case 2:
                                            $('#slot-loding').hide();
                                            return [2 /*return*/];
                                    }
                                });
                            }); }, 500);
                            return [2 /*return*/];
                        });
                    }); }
                }
            },
            dateClick: this.onDateClick.bind(this),
            eventClick: this.onEventClick.bind(this),
            //eventOrder: 'slotType',
            eventContent: function (arg) {
                var titleClass = arg.event.extendedProps.custom.titleClass ? arg.event.extendedProps.custom.titleClass : "ava-slot";
                var serialNumber = arg.event.extendedProps.custom.serialNumber ? arg.event.extendedProps.custom.serialNumber : '';
                var titleHtml = "<span class=\"" + titleClass + "\"><small>" + serialNumber + "</small>" + arg.event.title + "</span>";
                return { html: titleHtml };
            },
            datesSet: this.onDatesChanged.bind(this),
        };
        this.calendarEvents = [];
        this.calendarPlugins = [daygrid_1.default, timegrid_1.default, interaction_1.default];
        this.initialized = false;
    }
    CalenderSchedulerComponent.prototype.highlightWorkingDays = function () {
        var _this = this;
        if (this.workingHours == null)
            return;
        var today = new Date().toISOString().substring(0, 10);
        document.querySelectorAll('td.fc-daygrid-day').forEach(function (cell) {
            // Reset previous colors
            cell.style.backgroundColor = '';
            var frame = cell.querySelector('.fc-daygrid-day-frame');
            if (frame) {
                frame.style.backgroundColor = '';
            }
            var date = cell.getAttribute('data-date');
            if (!date)
                return;
            // Don't color today
            if (date === today)
                return;
            var d = new Date(date);
            var day = d.getDay();
            var workingDay = _this.workingHours.find(function (x) { return x.day === day && x.enabled; });
            if (workingDay) {
                cell.style.backgroundColor = '#d9fdd3';
                if (frame) {
                    frame.style.backgroundColor = '#d9fdd3';
                }
            }
        });
    };
    CalenderSchedulerComponent.prototype.onDatesChanged = function () {
        var _this = this;
        // Wait until FullCalendar has rendered the new month
        setTimeout(function () {
            _this.highlightWorkingDays();
        }, 0);
    };
    CalenderSchedulerComponent.prototype.onResize = function (event) {
        if (this.isMobile()) {
            this.calendarApi.changeView('timeGridDay');
        }
        else {
            this.calendarApi.changeView('dayGridMonth');
        }
        this.calendarApi.render();
    };
    CalenderSchedulerComponent.prototype.addEvent = function (event, calendarSerialNumber) {
        return __awaiter(this, void 0, void 0, function () {
            var existing;
            return __generator(this, function (_a) {
                if (calendarSerialNumber[event.id]) {
                    event.custom.serialNumber = calendarSerialNumber[event.id].serialNumber;
                    event.custom.titleClass = calendarSerialNumber[event.id].titleClass;
                }
                existing = this.calendarApi.getEventById(event.id);
                if (!existing) {
                    this.calendarApi.addEvent(event);
                }
                return [2 /*return*/];
            });
        });
    };
    CalenderSchedulerComponent.prototype.getScreenSize = function (event) {
        var scrHeight = window.innerHeight;
        var scrWidth = window.innerWidth;
        if (scrWidth <= 1025) {
            setTimeout(function () {
                $('tr.fc-scrollgrid-section-body').eq(0).hide();
                $('.mfs').css('display', 'none');
                $('#monthChangeButtons').css('display', 'block');
            }, 300);
        }
        else {
            //$('#monthChangeButtons').css('display', 'none');
            $('.mfs').css('display', 'block');
        }
        if (scrWidth >= 1350) {
            setTimeout(function () {
                $('.mfs').css('display', 'block');
            }, 300);
        }
        if (scrWidth <= 768) {
            setTimeout(function () {
                $('.fc-today-button').addClass('col-12');
                $('button.fc-today-button.fc-button.fc-button-primary.col-12').css('margin-left', '0');
            }, 300);
        }
        else {
            setTimeout(function () {
                $('.fc-today-button').removeClass('col-12');
            }, 300);
        }
    };
    CalenderSchedulerComponent.prototype.ngOnInit = function () {
        this.getScreenSize();
    };
    CalenderSchedulerComponent.prototype.ngAfterViewChecked = function () {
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
    };
    CalenderSchedulerComponent.prototype.isMobile = function () { return ('ontouchstart' in document.documentElement); };
    CalenderSchedulerComponent.prototype.ngOnChanges = function (changes) {
        var _this = this;
        if (!this.calendarApi) {
            this.changeDetectorRef.detectChanges();
            this.calendarApi = this.calendarComponent.getApi();
        }
        if (this.isMobile()) {
            this.calendarApi.changeView('timeGridDay');
        }
        else {
            this.calendarApi.changeView('dayGridMonth');
        }
        // Tutor changed -> Load working hours
        if (changes.tutorId && changes.tutorId.currentValue && changes.tutorId.currentValue !== changes.tutorId.previousValue) {
            /*this.getTutorWorkingHours();*/
            this.initializeDays();
            this.loadTutorWorkingHours().subscribe(function (res) {
                //this.workingHours = res ? res.workingHoursData : [];
                var _a;
                workingHourId: (_a = _this.workingHourId) !== null && _a !== void 0 ? _a : null,
                    _this.workingHours = _this.workingHours.map(function (day) {
                        var existing = res.workingHoursData.find(function (x) { return x.day === day.day; });
                        if (existing) {
                            _this.isTutorWorkingHoursExist = true;
                        }
                        return existing ? __assign(__assign({}, day), existing) : day;
                    });
                _this.renderAvailability();
            });
        }
        // Registered events changed
        if (changes.registerdEvents) {
            this.renderAvailability();
        }
    };
    CalenderSchedulerComponent.prototype.ngAfterViewInit = function () {
    };
    CalenderSchedulerComponent.prototype.loadTutorWorkingHours = function () {
        return this.tutorsService.getTutorWorkingHours(this.tutorId);
    };
    CalenderSchedulerComponent.prototype.loadEvents = function () { };
    CalenderSchedulerComponent.prototype.loadTutorAllEvents = function () {
        var _this = this;
        if (!this.tutorEvents) {
            return;
        }
        this.tutorEvents.map(function (t) {
            var d = new Date(t.date);
            var _a = t.fromTime.split(":"), fromHour = _a[0], fromMinute = _a[1];
            var _b = t.toTime.split(":"), toHour = _b[0], toMinute = _b[1];
            fromHour = parseInt(fromHour);
            fromMinute = parseInt(fromMinute);
            toHour = parseInt(toHour);
            toMinute = parseInt(toMinute);
            var event = {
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
            _this.calendarApi.addEvent(event);
        });
    };
    CalenderSchedulerComponent.prototype.renderAvailability = function () {
        var _this = this;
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
        this.registerdEvents.forEach(function (r) {
            _this.setAvailabilityEvents(r);
        });
        setTimeout(function () {
            _this.highlightWorkingDays();
        }, 0);
        this.renderComplete.emit();
    };
    CalenderSchedulerComponent.prototype.onDateClick = function (clickedDate) {
        if (!this.isDateEventEditable) {
            return;
        }
        var d = new Date();
        d.setHours(0, 0, 0, 0);
        clickedDate.date.setHours(0, 0, 0, 0);
        if (d > clickedDate.date) {
            //alert('You can not add/edit event on previous dates');
            this.toastr.warning('You can not add/edit event on previous dates!');
            return;
        }
        var obj = { date: clickedDate.dateStr, type: '', fromTime: '', toTime: '', selectedWeekIndex: '' };
        this.setEventOnWeek("", -1, "", "", obj);
    };
    CalenderSchedulerComponent.prototype.onEventClick = function (clickedEvent) {
        var _this = this;
        if (this.isViewOnly) {
            return;
        }
        //if (clickedEvent.event.extendedProps.custom.titleClass == 'slot-disabled') {
        if (['slot-disabled', 'ava-slot slot-active'].includes(clickedEvent.event.extendedProps.custom.titleClass)) {
            this.toastr.error('Slot already selected', 'Prohibated');
            return;
        }
        var d1 = new Date();
        var d2 = new Date(clickedEvent.event.extendedProps.custom.date);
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
            var currTime = new Date().getTime();
            var slotStart = new Date(clickedEvent.event.start).getTime();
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
            var startDate = clickedEvent.event.extendedProps.custom.date + 'T' + clickedEvent.event.extendedProps.custom.fromTime + ":00" + offsetStr;
            var checkSlot = {
                ownerId: this.ownerId,
                startDate: startDate
            };
            this.coursesService.checkSlotAvailability(checkSlot).subscribe(function (success) {
                if (success) {
                    _this.getEventsOnSidebar.emit(clickedEvent);
                }
                else {
                    var eventObj = void 0;
                    if (clickedEvent.event.extendedProps.custom.type == 'dateEvent') {
                        eventObj = _this.getSingleEvent(clickedEvent.event, 0);
                    }
                    else {
                        eventObj = _this.getPatternEvent(clickedEvent.event, 0);
                    }
                    clickedEvent.event.remove();
                    _this.calendarApi.addEvent(eventObj);
                    _this.calendarApi.render();
                    _this.toastr.warning('This slot is already selected,You can not choose this slot');
                }
            }, function (error) {
            });
            return;
        }
        ;
        var ev = clickedEvent.event.extendedProps.custom;
        if (ev.titleClass == 'ava-slot slot-active') {
            this.toastr.warning('You can not edit used slot!');
            return;
        }
        var addedIndex = -1;
        if (ev.type == 'weekEvent') {
            //addedIndex = this.getIndexOfRecurEvent(ev);
        }
        else {
            addedIndex = this.getIndexOfSingleEvent(clickedEvent.event.start);
        }
        this.setEventOnWeek("", addedIndex, ev.fromTime, ev.toTime, ev);
    };
    CalenderSchedulerComponent.prototype.getSingleEvent = function (ev, i) {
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
                serialNumber: i + 1,
                titleClass: 'slot-disabled'
            }
        };
    };
    CalenderSchedulerComponent.prototype.getPatternEvent = function (ev, i) {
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
                serialNumber: i + 1,
                titleClass: 'slot-disabled',
                originDate: ev.extendedProps.custom
            }
        };
    };
    CalenderSchedulerComponent.prototype.getIndexOfSingleEvent = function (start) {
        start = start.getTime();
        var idx = this.addedEvents.findIndex(function (aa) {
            var tm = new Date(aa.startTime).getTime();
            return tm == start && aa.dayOfWeek == -1;
        });
        return idx;
    };
    CalenderSchedulerComponent.prototype.onEventRender = function (info) {
        var title = info.el.find('.fc-title');
        title.html(title.text());
    };
    CalenderSchedulerComponent.prototype.setEventOnWeek = function (i, addedIndex, fromTime, toTime, selectedDate) {
        var _this = this;
        if (addedIndex === void 0) { addedIndex = -1; }
        if (fromTime === void 0) { fromTime = ""; }
        if (toTime === void 0) { toTime = ""; }
        if (selectedDate === void 0) { selectedDate = { date: '', type: '', fromTime: '', toTime: '', selectedWeekIndex: '' }; }
        var enabledDay = this.workingHours.find(function (x) { return x.enabled; });
        if (!enabledDay) {
            this.toastr.error('Tutor working hours not setup!');
            return;
        }
        var day = new Date(selectedDate.date).getDay();
        var workingDay = this.workingHours.find(function (x) { return x.day === day && x.enabled; });
        if (!workingDay) {
            this.toastr.error('Selected date is not a tutor working day.');
            return;
        }
        if (!this.isDateEventEditable) {
            return;
        }
        //this.selectedWeekIndex = i;
        //let evts = this.weekdays[this.selectedWeekIndex] ? this.weekdays[this.selectedWeekIndex].events : (this.eventOnDate[selectedDate.date] || {})
        var dialogRef = this.dialog.open(availability_dialog_1.AvailabilityDialog, {
            maxWidth: '80vw',
            width: '50%',
            //height: '72%',
            panelClass: ["myClass"],
            data: {
                that: this, addedIndex: addedIndex, selectedDate: selectedDate, dialogText: "text", fromTime: fromTime, toTime: toTime, page: this.fromSettingPage,
                workingHours: this.workingHours.filter(function (x) { return x.enabled; })
            }
        });
        this.loadTutorWorkingHours();
        var subscribeDialog = dialogRef.componentInstance.onSubmit.subscribe(function (data) {
            _this.newChange = true;
            var idx = data.addedIndex;
            _this.selectedWeekIndex = data.selectedWeekIndex;
            if (_this.selectedWeekIndex == -1) {
                var d = new Date(selectedDate.date);
                var id = selectedDate.date + "-" + data.fromTime + "-" + data.toTime;
                var oldId = selectedDate.date + "-" + data.oldFromTime + "-" + data.oldToTime;
                var oldEvent = _this.calendarApi.getEventById(oldId);
                if (oldEvent) {
                    oldEvent.remove();
                }
                if (_this.eventOnDate[selectedDate.date]) {
                    delete _this.eventOnDate[selectedDate.date][data.oldFromTime + "-" + data.oldToTime];
                }
                data.startTime = new Date(selectedDate.date);
                data.endTime = new Date(selectedDate.date);
                if (data.startTime.getTimezoneOffset() > 0) {
                    //data.startTime.setTime(data.startTime.getTime() + data.startTime.getTimezoneOffset() * 60 * 1000);
                    //data.endTime.setTime(data.endTime.getTime() + data.endTime.getTimezoneOffset() * 60 * 1000);
                    //d.setTime(d.getTime() + d.getTimezoneOffset() * 60 * 1000);
                    _this.utilities.toReachGmt(data.startTime);
                    _this.utilities.toReachGmt(data.endTime);
                    _this.utilities.toReachGmt(d);
                }
                data.startTime.setHours(data.fromHour, data.fromMinute, 0, 0);
                data.endTime.setHours(data.toHour, data.toMinute, 0, 0);
                if (data.selectedDate.type == 'weekEvent') {
                    _this.storeDeletedEvent(data, d);
                }
                if (data.isDelete) {
                    if (data.selectedDate.type != 'weekEvent') {
                        _this.addedEvents.splice(data.addedIndex, 1);
                    }
                    if (dialogRef) {
                        dialogRef.close();
                    }
                    return false;
                }
                _this.setSingleEvent(data, selectedDate.date, dialogRef);
                return;
            }
            var x, z, recurStart = '';
            //if (data.oldFromTime) {
            if (idx != -1) {
                x = new Date(_this.addedEvents[idx]['startTime']);
                //x= new Date(data.recurStart);
                var currDate = new Date();
                if (x.getTime() < currDate.getTime()) { //Recur start less than current date than keep old date event
                    for (var kk = x; kk < currDate; kk.setDate(kk.getDate() + 7)) {
                        var startTime_1 = new Date(kk);
                        var endTime_1 = new Date(kk);
                        startTime_1.setHours(data.fromHour, data.fromMinute, 0, 0);
                        endTime_1.setHours(data.toHour, data.toMinute, 0, 0);
                        /* by bharat: ignore if series start before current time */
                        if (startTime_1.getTime() < currDate.getTime()) {
                            continue;
                        }
                        /*data.startTime = startTime;*/
                        var _a = _this.utilities.getTimeZoneOffsetAddedEvent(data), stDateTimeZone = _a[0], currentTimeZone = _a[1];
                        var obj = {
                            "title": data.fromTime + "-" + data.toTime,
                            "tutorId": _this.tutorId,
                            "dayOfWeek": -1,
                            "specificDate": _this.getEventTime(startTime_1),
                            "startTime": _this.getEventTime(startTime_1),
                            "endTime": _this.getEventTime(endTime_1),
                            "slotType": 2,
                            "slotDescription": "Past date in seires converted to single",
                            "timeZoneDiff": currentTimeZone,
                            "currentZoneDiff": stDateTimeZone
                        };
                        _this.addedEvents.push(obj);
                        data.noOfWeek = data.noOfWeek - 1;
                    }
                    x = new Date();
                }
            }
            else {
                x = new Date(data.selectedDate.date);
            }
            if (x.getTimezoneOffset() > 0) {
                _this.utilities.toReachGmt(x);
            }
            data.selectedWeekIndex = parseInt(data.selectedWeekIndex);
            if (x.getDay() != data.selectedWeekIndex) {
                x.setDate(x.getDate() + (data.selectedWeekIndex + 7 - x.getDay()) % 7);
            }
            z = new Date();
            var duration = data.noOfWeek * 7;
            z.setTime(x.getTime() + (duration * 24 * 60 * 60 * 1000));
            z.setHours(data.fromHour, data.fromMinute, 0, 0);
            var startTime = new Date(x);
            var endTime = new Date(z);
            startTime.setHours(data.fromHour, data.fromMinute, 0, 0);
            endTime.setHours(data.toHour, data.toMinute, 0, 0);
            var excludeDates = [];
            if (data.oldFromTime) {
                excludeDates = _this.getExcludedDatePattern(data, startTime, endTime);
            }
            if (data.excludedDatesInPattern) {
                data.excludedDatesInPattern.map(function (dm) {
                    excludeDates.push(dm);
                    _this.storeDeletedEventInPattern(data, dm, 'notDelete');
                });
            }
            if (!recurStart) {
                recurStart = new Date(x);
            }
            data.recurStart = recurStart;
            data.startTime = startTime;
            data.endTime = endTime;
            var dateOffset = 24 * 60 * 60 * 1000 * 7; //substract 7 days from endtime to get series enddate
            var edt = new Date(data.endTime);
            edt.setTime(edt.getTime() - dateOffset);
            var sdDateTimeZone = data.startTime.getTimezoneOffset();
            var edDateTimeZone = edt.getTimezoneOffset();
            //If DST Applicable on current timezone then splite the series
            if (_this.utilities.isDSTCheck() && data.oldFromTime == '') {
                //Here DST overlapping is detcted then split this in to separate event
                var lastIndex = 0;
                var splitEventArray = [];
                var obj1 = Object.assign({}, data);
                splitEventArray.push(obj1);
                var currentNoOfWeek = data.noOfWeek;
                splitEventArray[lastIndex]['noOfWeek'] = 0;
                var lastTimeZone = sdDateTimeZone;
                for (var i = 0; i < currentNoOfWeek; i++) {
                    var calcDate = new Date(data.startTime);
                    calcDate.setTime(calcDate.getTime() + 7 * i * 60 * 60 * 1000 * 24);
                    if (lastTimeZone != calcDate.getTimezoneOffset()) {
                        lastIndex = lastIndex + 1;
                        var obj2 = Object.assign({}, data);
                        splitEventArray.push(obj2);
                        calcDate.setHours(data.fromHour, data.fromMinute, 0, 0);
                        splitEventArray[lastIndex]['startTime'] = calcDate;
                        splitEventArray[lastIndex]['noOfWeek'] = 1;
                        lastTimeZone = calcDate.getTimezoneOffset();
                    }
                    else {
                        var edTime = new Date(calcDate);
                        edTime.setHours(data.toHour, data.toMinute, 0, 0);
                        splitEventArray[lastIndex]['endTime'] = edTime;
                        splitEventArray[lastIndex]['noOfWeek'] += 1;
                    }
                }
                splitEventArray.map(function (s) {
                    var endT = new Date();
                    endT.setTime(s.startTime.getTime() + (s.noOfWeek * 7 * 24 * 60 * 60 * 1000));
                    endT.setHours(data.toHour, data.toMinute, 0, 0);
                    _this.setPatternEvent(s.startTime, endT, excludeDates, s, dialogRef);
                });
            }
            else {
                _this.setPatternEvent(x, z, excludeDates, data, dialogRef);
            }
        });
    };
    CalenderSchedulerComponent.prototype.storeDeletedEvent = function (data, d) {
        var startTime = new Date(data.selectedDate.date + "T" + data.oldFromTime);
        var endTime = new Date(data.selectedDate.date + "T" + data.oldToTime);
        var _a = this.utilities.getTimeZoneOffsetAddedEvent(data), stDateTimeZone = _a[0], currentTimeZone = _a[1];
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
    };
    CalenderSchedulerComponent.prototype.storeDeletedEventInPattern = function (data, date, action, event) {
        //if (!data.isDelete) {
        //    return;
        //}
        //let id = date + "-" + data.fromTime + "-" + data.toTime;
        //let stTime = date + "T" + data.fromTime + ":00";
        //let edTime = date + "T" + data.toTime + ":00"
        //let startTime = new Date(stTime);
        //let endTime = new Date(edTime);
        if (action === void 0) { action = ''; }
        if (event === void 0) { event = ''; }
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
    };
    CalenderSchedulerComponent.prototype.getExcludedDatePattern = function (data, startTime, endTime) {
        var st = new Date(startTime).getTime();
        var et = new Date(endTime).getTime();
        var exDates = [];
        var remIndex = [];
        for (var i = 0; i < this.deletedEvents.length; i++) {
            var item = this.deletedEvents[i];
            var tt = new Date(item.startTime).getTime();
            if (item.title == data.oldFromTime + "-" + data.oldToTime && st <= tt && et >= tt) {
                if (data.isDelete) {
                    remIndex.push(i);
                }
                else {
                    exDates.push(item.startTime.split("T")[0]);
                    this.deletedEvents[i].startTime = this.deletedEvents[i].startTime.replace(data.oldFromTime, data.fromTime);
                    this.deletedEvents[i].title = data.fromTime + "-" + data.toTime;
                }
            }
        }
        for (var j = remIndex.length - 1; j >= 0; j--) {
            this.deletedEvents.splice(this.deletedEvents[j], 1);
        }
        return exDates;
    };
    CalenderSchedulerComponent.prototype.setPatternEvent = function (x, z, excludeDates, data, dialogRef) {
        if (dialogRef === void 0) { dialogRef = null; }
        var promises = [];
        var _a = this.utilities.getTimeZoneOffsetAddedEvent(data), stDateTimeZone = _a[0], currentTimeZone = _a[1];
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
            }
            else {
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
        }
        else {
            this.addedEvents.splice(data.addedIndex, 1);
        }
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        var currUnixTime = new Date().getTime();
        // Check tutor working hours
        if (!this.validatePatternEvents(x, z, data)) {
            this.addedEvents = [];
            return false;
        }
        for (var d = x; d < z; d.setDate(d.getDate() + 7)) {
            var dt = d.getFullYear() + "-" + pad(d.getMonth() + 1) + "-" + pad(d.getDate());
            if (excludeDates.includes(dt)) {
                continue;
            }
            /*  if (data.intialRender) {*/
            var currentTimeZone_1 = this.utilities.getOffsetOfTimezone();
            var d2 = new Date(dt + 'T' + data.toTime + ':00'); // + currentTimeZone);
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
    };
    CalenderSchedulerComponent.prototype.setSingleEvent = function (data, date, dialogRef, titleClass) {
        if (dialogRef === void 0) { dialogRef = null; }
        if (titleClass === void 0) { titleClass = ''; }
        var eventIndex;
        if (!data.hasOwnProperty('addedIndex')) {
            eventIndex = -1;
        }
        else {
            eventIndex = data.addedIndex;
        }
        var fromTime = data.fromTime;
        var toTime = data.toTime;
        var startTime = data.startTime;
        var endTime = data.endTime;
        var idx = (eventIndex >= 0) ? data.addedIndex : -1;
        var d = new Date(date);
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        date = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate());
        //  d.setTime(d.getTime() + d.getTimezoneOffset() * 60 * 1000);
        var id = date + "-" + data.fromTime + "-" + data.toTime;
        var serialNumber = 0;
        if (!titleClass) {
            titleClass = this.checkBookedSlot(date, data.fromTime);
            debugger;
        }
        else {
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
        var event = {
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
            };
            ;
        }
        else {
            this.eventOnDate[date][event.title] = {
                from_time: fromTime,
                to_time: toTime
            };
            ;
        }
        var _a = this.utilities.getTimeZoneOffsetAddedEvent(data), stDateTimeZone = _a[0], currentTimeZone = _a[1];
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
            };
        }
        else {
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
            var currEvent = this.calendarApi.getEventById(id);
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
    };
    CalenderSchedulerComponent.prototype.setWeekEvent = function (d, data) {
        var originDate;
        //this.utilities.toReachGmt(d);
        //let date = d.toISOString().slice(0, 10);
        var date = this.utilities.getDate(d);
        var titleClass = this.checkBookedSlot(date, data.fromTime);
        var id = date + "-" + data.fromTime + "-" + data.toTime;
        var oldId = date + "-" + data.oldFromTime + "-" + data.oldToTime;
        var oldEvent = this.calendarApi.getEventById(oldId);
        if (oldEvent) {
            if (oldEvent.extendedProps.custom.type != 'dateEvent') {
                originDate = oldEvent.extendedProps.custom.originDate;
                oldEvent.remove();
            }
        }
        else {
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
            data.startTime = new Date(date + 'T' + data.fromTime);
            data.endTime = new Date(date + 'T' + data.toTime);
            var adIndex = this.getIndexOfSingleEvent(oldEvent.start);
            var currDate = new Date();
            if (data.startTime.getTime() >= currDate.getTime() && adIndex == -1) {
                data.serialNumber = oldEvent.extendedProps.custom.serialNumber;
                this.setSingleEvent(data, date, null, oldEvent.extendedProps.custom.titleClass);
            }
            var tt = data.fromTime + "-" + data.toTime;
            if (!this.eventOnDate[date]) {
                this.eventOnDate[date] = {};
                this.eventOnDate[date][tt] = {
                    from_time: data.fromTime,
                    to_time: data.toTime
                };
            }
            else {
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
        var event = {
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
        }
        else {
            this.eventOnDate[date][event.title] = {
                from_time: data.fromTime,
                to_time: data.toTime
            };
        }
        if (titleClass) {
            var currEvent = this.calendarApi.getEventById(id);
            if (currEvent) {
                currEvent.remove();
            }
            var md = new Date(date);
            var monthNames = { "January": '01', "February": '02', "March": '03', "April": '04', "May": '05', "June": '06', "July": '07', "August": '08', "September": '09', "October": '10', "November": '11', "December": '12' };
            var _a = this.calendarApi.currentData.viewTitle.split(' '), currMonthName = _a[0], currYear = _a[1];
            var newDt = date.split('-');
            newDt.pop();
            var monthDt = newDt.join('-');
            /*let monthDt = [md.getFullYear(), ('0' + (md.getMonth() + 1)).slice(-2)].join('-');*/
            /*let md1 = new Date();*/
            /*let monthDt1 = [md.getFullYear(), ('0' + (md.getMonth() + 1)).slice(-2)].join('-');*/
            var monthDt1 = currYear + '-' + monthNames[currMonthName];
            if (date.includes(monthDt1)) {
                this.calendarApi.addEvent(event);
            }
            else {
                if (!this.monthEvents[monthDt]) {
                    this.monthEvents[monthDt] = { visited: false, events: [] };
                }
                var exists = this.monthEvents[monthDt].events.some(function (e) { return e.id === event.id; });
                if (!exists) {
                    this.monthEvents[monthDt].events.push(event);
                }
            }
        }
    };
    CalenderSchedulerComponent.prototype.getEventTime = function (d) {
        var timeZoneStirng = this.utilities.getOffsetOfTimezone();
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        return d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes()) + ':'
            + pad(d.getSeconds());
    };
    CalenderSchedulerComponent.prototype.setAvailabilityEvents = function (event) {
        var slotType = {
            'Pattern': 0,
            'Deleted': 1,
            'Added': 2
        };
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        var daysObj = {
            'Sunday': 0,
            'Monday': 1,
            'Tuesday': 2,
            'Wednesday': 3,
            'Thursday': 4,
            'Friday': 5,
            'Saturday': 6
        };
        var weekDayIndex = daysObj[event.dayOfWeek] >= 0 ? daysObj[event.dayOfWeek] : -1;
        var dataObj;
        if (event.dayOfWeek == -1) {
            var startTime = new Date(event.startTime);
            var endTime = new Date(event.endTime);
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
            var fromTime = pad(startTime.getHours()) + ":" + pad(startTime.getMinutes());
            var toTime = pad(endTime.getHours()) + ":" + pad(endTime.getMinutes());
            var data = {
                fromTime: fromTime,
                toTime: toTime,
                startTime: startTime,
                endTime: endTime,
                timeZoneDiff: event.timeZoneDiff
            };
            //let dt = event.startTime.split("T")[0];
            var dt = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate());
            if (slotType[event.slotType] == 1) {
                //this.storeDeletedEventInPattern(data, dt,'', event)
                this.deleteSingleEventForPattern(data, dt);
                return;
            }
            else {
                this.setSingleEvent(data, dt, null);
            }
        }
        else {
            var stdate = event.startTime;
            var x = new Date(stdate);
            //if (x.getDay() != weekDayIndex) {
            //    x.setDate(x.getDate() + (weekDayIndex + 7 - x.getDay()) % 7);
            //}
            var recurStart = new Date(x);
            var duration = event.noOfWeek * 7;
            var z = new Date();
            z.setTime(x.getTime() + (duration * 24 * 60 * 60 * 1000));
            var startTime = new Date(event.startTime);
            var endTime = new Date(event.endTime);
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
            var excludeDates = [];
            var fromHour = startTime.getHours();
            var fromMinute = startTime.getMinutes();
            var toHour = endTime.getHours();
            var toMinute = endTime.getMinutes();
            var fromTime = pad(fromHour) + ":" + pad(fromMinute);
            var toTime = pad(toHour) + ":" + pad(toMinute);
            if (weekDayIndex == 5) {
            }
            var dt = startTime.getFullYear() + '-' + pad(startTime.getMonth() + 1) + '-' + pad(startTime.getDate());
            var data = {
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
            };
            this.setPatternEvent(x, z, excludeDates, data);
        }
    };
    CalenderSchedulerComponent.prototype.adjustTimeZone = function (startTime, event) {
        if (this.utilities.isDST(startTime) === false && this.utilities.isDST(new Date()) === true) {
            event.timeZoneDiff = event.timeZoneDiff + 1;
        }
        if (this.utilities.isDST(startTime) === true && this.utilities.isDST(new Date()) === false) {
            event.timeZoneDiff = event.timeZoneDiff - 1;
        }
    };
    CalenderSchedulerComponent.prototype.convertOrignalTime = function (dt, event) {
        var actTimeZone = ((event.timeZoneDiff - event.currentZoneDiff) * 60);
        dt.setTime(dt.getTime() + (actTimeZone * 60000));
    };
    CalenderSchedulerComponent.prototype.convertCurrentTimeZone = function (dt, event) {
        var currentTimeZone = new Date().getTimezoneOffset() * (-1);
        var timeZone = currentTimeZone - (event.timeZoneDiff * 60);
        //let timeZone = 0;
        dt.setTime(dt.getTime() + (timeZone * 60000));
        //this.adjustDST(dt);
    };
    CalenderSchedulerComponent.prototype.showInformation = function () {
        var dialogRef = this.dialog.open(tutor_info_dialog_component_1.TutorInfoDialogComponent, {
            maxWidth: '46vw',
            panelClass: ["myInfoClass"],
            data: { type: 'CAL', page: this.fromSettingPage }
        });
    };
    CalenderSchedulerComponent.prototype.showHoursInformation = function () {
        return;
    };
    CalenderSchedulerComponent.prototype.getBookEventTime = function (d) {
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        return d.getFullYear() + '-'
            + pad(d.getMonth() + 1) + '-'
            + pad(d.getDate()) + 'T'
            + pad(d.getHours()) + ':'
            + pad(d.getMinutes());
    };
    CalenderSchedulerComponent.prototype.getTimeZoneOfDate = function (dt) {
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
    CalenderSchedulerComponent.prototype.makeBookedSlotObj = function () {
        var _this = this;
        var startTime;
        this.bookedSlotObj = {};
        if (this.bookedSlot) {
            this.bookedSlot.map(function (b) {
                var timeZoneDiff = 0;
                //let dateTimeZone = this.getTimeZoneOfDate(b.startDate);
                var stLength = b.startDate.length;
                var stDateStr = b.startDate.substring(0, stLength - 6);
                var currTimeZone = _this.utilities.getOffset() * 60;
                var dateTimeZone = _this.utilities.getTimeZoneOfDate(b.startDate);
                var stDate = new Date(stDateStr);
                stDate.setTime(stDate.getTime() + ((currTimeZone - dateTimeZone) * 60000));
                _this.utilities.adjustDST(stDate);
                //let oldStartDate = new Date(b.startDate);
                /*let timeZone = currentTimeZone - (timeZoneDiff * 60);*/
                /*oldStartDate.setTime(oldStartDate.getTime() - (dateTimeZone * 60000));*/
                var currentTimeZone = new Date().getTimezoneOffset() * (-1);
                /*oldStartDate.setTime(oldStartDate.getTime() + (currentTimeZone * 60000));*/
                //startTime = this.getBookEventTime(oldStartDate);
                startTime = _this.getBookEventTime(stDate);
                if (!_this.bookedSlotObj[startTime]) {
                    _this.bookedSlotObj[startTime] = {};
                }
                _this.bookedSlotObj[startTime][b.courseId] = 1;
            });
        }
    };
    CalenderSchedulerComponent.prototype.checkBookedSlot = function (dt, fromTime) {
        //
        var titleClass = 'ava-slot';
        var date = dt + 'T' + fromTime;
        if (this.bookedSlot) {
            if (this.bookedSlotObj[date]) {
                titleClass = (this.bookedSlotObj[date][this.courseId] || this.isBookedSlotVisible) ? "ava-slot slot-active" : "slot-disabled";
            }
            else {
                titleClass = 'ava-slot';
            }
        }
        return titleClass;
    };
    CalenderSchedulerComponent.prototype.changeMonthNext = function () {
        var calendarApi = this.calendarComponent.getApi();
        var d = new Date(calendarApi.getDate());
        d.setMonth(d.getMonth() + 1);
        calendarApi.gotoDate(d.toISOString().split("T")[0]); // call a method on the Calendar object
    };
    CalenderSchedulerComponent.prototype.changeMonthPre = function () {
        var calendarApi = this.calendarComponent.getApi();
        var d = new Date(calendarApi.getDate());
        d.setMonth(d.getMonth() - 1);
        calendarApi.gotoDate(d.toISOString().split("T")[0]); // call a method on the Calendar object
    };
    CalenderSchedulerComponent.prototype.deleteSingleEventForPattern = function (data, date) {
        var id = date + "-" + data.fromTime + "-" + data.toTime;
        if (this.calendarApi.getEventById(id)) {
            this.calendarApi.getEventById(id).remove();
        }
        var _a = this.utilities.getTimeZoneOffsetAddedEvent(data), stDateTimeZone = _a[0], currentTimeZone = _a[1];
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
    };
    //This are the new implimentation by bharat for checking tutor working hours before generate event on calender
    CalenderSchedulerComponent.prototype.saveAvailabilityClick = function () {
        if (this.saveAvailability) {
            this.saveAvailability();
        }
    };
    CalenderSchedulerComponent.prototype.timeToMinutes = function (time) {
        var t = time.split(':');
        return Number(t[0]) * 60 + Number(t[1]);
    };
    CalenderSchedulerComponent.prototype.isWithinWorkingHours = function (start, end) {
        if (!this.workingHours) {
            return false;
        }
        var day = start.getDay();
        //if (this.isTutorWorkingHoursExist && this.workingHours.find(x => x.day === day && !x.enabled))
        //    return true;
        var dayData = this.workingHours.find(function (x) { return x.day === day && x.enabled; });
        if (!dayData)
            return false;
        var startMinute = start.getHours() * 60 + start.getMinutes();
        var endMinute = end.getHours() * 60 + end.getMinutes();
        for (var _i = 0, _a = dayData.slots; _i < _a.length; _i++) {
            var slot = _a[_i];
            var slotStart = this.timeToMinutes(slot.startTime);
            var slotEnd = this.timeToMinutes(slot.endTime);
            if (startMinute >= slotStart && endMinute <= slotEnd)
                return true;
        }
        return false;
    };
    CalenderSchedulerComponent.prototype.validateSingleEvent = function (startTime, endTime, isNewEvent) {
        if (isNewEvent === void 0) { isNewEvent = false; }
        debugger;
        var now = new Date();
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
    };
    CalenderSchedulerComponent.prototype.validatePatternEvents = function (x, z, data) {
        if (this.isTutorWorkingHoursExist) {
            var invalidDates = [];
            for (var d = new Date(x); d < z; d.setDate(d.getDate() + 7)) {
                var start = new Date(d);
                start.setHours(data.fromHour, data.fromMinute, 0, 0);
                var end = new Date(d);
                end.setHours(data.toHour, data.toMinute, 0, 0);
                if (!this.isWithinWorkingHours(start, end)) {
                    invalidDates.push(this.datePipe.transform(start, 'dd MMM yyyy'));
                }
            }
            if (invalidDates.length > 0) {
                this.toastr.error("The selected recurring availability is outside your working hours on: " + invalidDates.join(', '));
                return false;
            }
        }
        return true;
    };
    /* Tutor Working Hours Start*/
    CalenderSchedulerComponent.prototype.initializeDays = function () {
        this.workingHours = [
            { day: 0, shortName: 'S', dayName: 'Sunday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 1, shortName: 'M', dayName: 'Monday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 2, shortName: 'T', dayName: 'Tuesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 3, shortName: 'W', dayName: 'Wednesday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 4, shortName: 'T', dayName: 'Thursday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 5, shortName: 'F', dayName: 'Friday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
            { day: 6, shortName: 'S', dayName: 'Saturday', enabled: false, slots: [{ startTime: '', endTime: '' }] },
        ];
    };
    CalenderSchedulerComponent.prototype.toggleDay = function (day) {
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
    CalenderSchedulerComponent.prototype.getSelectedDays = function () {
        if (!this.workingHours) {
            return;
        }
        return this.workingHours.filter(function (x) { return x.enabled; });
    };
    CalenderSchedulerComponent.prototype.addBreak = function (day) {
        day.slots.push({
            startTime: '',
            endTime: ''
        });
    };
    CalenderSchedulerComponent.prototype.removeSlot = function (day, index) {
        day.slots.splice(index, 1);
    };
    CalenderSchedulerComponent.prototype.isValidTime = function (slot) {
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
    CalenderSchedulerComponent.prototype.validateTimeRange = function (slot) {
        return slot.startTime.localeCompare(slot.endTime) < 0;
    };
    CalenderSchedulerComponent.prototype.validateOverlap = function (day) {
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
    CalenderSchedulerComponent.prototype.validateWorkingHours = function () {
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
    CalenderSchedulerComponent.prototype.save = function () {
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
            _this.renderAvailability();
        });
    };
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "fromPage", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "isWorkingHoursVisible", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "isWeekVisible", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "isViewOnly", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "tutorEvents", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "tutorId", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "registerdEvents", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "isDateEventEditable", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "bookedSlot", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "isBookedSlotVisible", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "showAvailabilityPopup", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "courseId", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "ownerId", void 0);
    __decorate([
        core_1.Output(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "getEventsOnSidebar", void 0);
    __decorate([
        core_1.Output(),
        __metadata("design:type", Object)
    ], CalenderSchedulerComponent.prototype, "renderComplete", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Boolean)
    ], CalenderSchedulerComponent.prototype, "fromSettingPage", void 0);
    __decorate([
        core_1.Input(),
        __metadata("design:type", Function)
    ], CalenderSchedulerComponent.prototype, "saveAvailability", void 0);
    __decorate([
        core_1.ViewChild('fullcalendar'),
        __metadata("design:type", angular_1.FullCalendarComponent)
    ], CalenderSchedulerComponent.prototype, "calendarComponent", void 0);
    __decorate([
        core_1.HostListener('window:resize', ['$event']),
        __metadata("design:type", Function),
        __metadata("design:paramtypes", [Object]),
        __metadata("design:returntype", void 0)
    ], CalenderSchedulerComponent.prototype, "onResize", null);
    CalenderSchedulerComponent = __decorate([
        core_1.Component({
            selector: 'app-calender-scheduler',
            templateUrl: './calender-scheduler.component.html',
            styleUrls: ['./calender-scheduler.component.scss']
        }),
        __metadata("design:paramtypes", [dialog_1.MatDialog, core_1.ChangeDetectorRef, ngx_toastr_1.ToastrService, services_1.CoursesService, helpers_1.UtilitiesHelper, services_1.TutorsService, common_1.DatePipe])
    ], CalenderSchedulerComponent);
    return CalenderSchedulerComponent;
}());
exports.CalenderSchedulerComponent = CalenderSchedulerComponent;
//# sourceMappingURL=calender-scheduler.component.js.map