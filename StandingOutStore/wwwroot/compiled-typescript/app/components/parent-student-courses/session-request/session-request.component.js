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
exports.SessionRequestComponent = void 0;
var core_1 = require("@angular/core");
var forms_1 = require("@angular/forms");
var ngx_toastr_1 = require("ngx-toastr");
var $ = require("jquery");
var rxjs_1 = require("rxjs");
var operators_1 = require("rxjs/operators");
var services_1 = require("../../../services");
var calender_scheduler_component_1 = require("../../calender-scheduler/calender-scheduler.component");
var SessionRequestComponent = /** @class */ (function () {
    function SessionRequestComponent(fb, toastr, parentStudentCourseService, coursesService, usersService, settingsService) {
        this.fb = fb;
        this.toastr = toastr;
        this.parentStudentCourseService = parentStudentCourseService;
        this.coursesService = coursesService;
        this.usersService = usersService;
        this.settingsService = settingsService;
        this.isAuthenticated = isAuthenticated;
        this.requestUserId = requestUserId;
        this.isRequestSend = isRequestSend;
        this.subjectData = [];
        this.StudyLevels = [];
        this.selectedTutorsData = {};
        this.selectedTutorId = '';
        this.selectedSubjectId = '';
        this.selectedLevelId = '';
        this.selectedClassSizeValue = 1;
        this.maxSizeOfClass = 0;
        this.selectedEvent = [];
        this.currentStep = 1;
        this.stepMove = 0;
        this.showAvailabilityPopup = false;
        this.editSlot = false;
        this.tutorAvailable = false;
        this.isUnder18Allowed = false;
        this.isOver18Allowed = true;
        this.hasGoogleAccountLinked = false;
        this.allowedPrivateLesson = -1;
        this.allowedPublicLesson = -1;
        this.courseId = '';
        this.editedCourse = null;
        this.isSupportedPayout = true;
        this.userStripeCountryId = null;
        this.conversionPercent = 0;
        this.conversionFlat = 0;
        this.CompanycompanyCourseFormSubmitted = false;
        this.user = null;
        this.parentStudentUserType = 'student';
        this.validationMsgs = {
            emailAddress: [
                { type: 'email', message: 'Enter a valid email' }
            ]
        };
    }
    Object.defineProperty(SessionRequestComponent.prototype, "SessionRequestFormControls", {
        get: function () {
            return this.SessionRequestForm.controls;
        },
        enumerable: false,
        configurable: true
    });
    Object.defineProperty(SessionRequestComponent.prototype, "emailFormData", {
        get: function () {
            return this.inviteEmails;
        },
        enumerable: false,
        configurable: true
    });
    SessionRequestComponent.prototype.ngOnInit = function () {
        var _this = this;
        if (this.isRequestSend) {
            this.toastr.success('Your booking request has been submitted!');
            setTimeout(function () {
                _this.coursesService.cleanSessionRequest();
                window.location.href = 'my/timetable';
            }, 2000);
        }
        $('.loading').show();
        this.selectedTutorId = localStorage.getItem('tutorId');
        if (!this.selectedTutorId) {
            window.location.href = '/';
            return;
        }
        this.initializeForm();
        this.updateCurrentStepFromStorage();
        rxjs_1.forkJoin({
            subjects: this.getAllSubject(),
            availability: this.getTutorAvailability(this.selectedTutorId),
            subscription: this.loadTutorSubscriptionFeatures()
        }).subscribe({
            next: function () {
                _this.restoreSessionRequestFromStorage();
                $('.loading').hide();
            },
            error: function (error) {
                console.error('Error loading session request data.', error);
                $('.loading').hide();
            }
        });
        if (this.isAuthenticated === 'True') {
            this.getUser();
        }
    };
    SessionRequestComponent.prototype.initializeForm = function () {
        this.SessionRequestForm = this.fb.group({
            sessionRequestId: [null],
            requestUserId: [requestUserId],
            isUnder18: [false, forms_1.Validators.required],
            maxClassSize: [this.selectedClassSizeValue, forms_1.Validators.required],
            subjectId: ['', forms_1.Validators.required],
            studyLevelId: ['', forms_1.Validators.required],
            timeSlots: this.fb.array([]),
            name: ['', [forms_1.Validators.required, forms_1.Validators.maxLength(60)]],
            description: ['', forms_1.Validators.maxLength(999)],
            inviteEmails: this.fb.array([]),
            tutorId: [this.selectedTutorId],
            requiresGoogleAccount: [false],
            requestStatus: ['Pending']
        });
        this.timeSlots = this.SessionRequestForm.get('timeSlots');
        this.inviteEmails = this.SessionRequestForm.get('inviteEmails');
        this.createEmailFormGroup(this.selectedClassSizeValue);
    };
    SessionRequestComponent.prototype.updateCurrentStepFromStorage = function () {
        var storedStep = localStorage.getItem('currentStep');
        var storedStepMove = localStorage.getItem('stepMove');
        if (storedStep !== null) {
            this.currentStep = Number(storedStep);
        }
        if (storedStepMove !== null) {
            this.stepMove = Number(storedStepMove);
        }
    };
    SessionRequestComponent.prototype.loadTutorSubscriptionFeatures = function () {
        var _this = this;
        return this.parentStudentCourseService
            .getSubScriptionFeatureByTutor(this.selectedTutorId)
            .pipe(operators_1.tap(function (res) {
            var _a, _b, _c;
            _this.maxSizeOfClass =
                (_a = res === null || res === void 0 ? void 0 : res.tutorDashboard_CreateLesson_Session_MaxPersons) !== null && _a !== void 0 ? _a : 0;
            _this.allowedPrivateLesson =
                (_b = res === null || res === void 0 ? void 0 : res.tutorDashboard_CreateCourse_PrivateLessonCount) !== null && _b !== void 0 ? _b : -1;
            _this.allowedPublicLesson =
                (_c = res === null || res === void 0 ? void 0 : res.tutorDashboard_CreateCourse_PublicLessonCount) !== null && _c !== void 0 ? _c : -1;
        }));
    };
    SessionRequestComponent.prototype.setCurrentStep = function (step, moveNext, isSubmit) {
        var _this = this;
        var _a;
        if (moveNext === void 0) { moveNext = 'Y'; }
        if (isSubmit === void 0) { isSubmit = true; }
        console.log("Step Click:", step);
        var scrollTo = $('#scroolHere');
        if (scrollTo.length) {
            $('html,body').animate({
                scrollTop: scrollTo.offset().top - 130,
                scrollLeft: 0
            });
        }
        // Do not allow moving forward without selecting a time slot
        if (this.currentStep === 5 && step !== 5 && this.selectedEvent.length === 0) {
            this.toastr.error('Please select at least one slot!');
            return;
        }
        // Calendar changes must be saved before moving forward
        if (((_a = this.calendarRef) === null || _a === void 0 ? void 0 : _a.newChange) && this.currentStep === 5 && !isSubmit) {
            this.toastr.error('Please save calendar data!');
            return;
        }
        // Do not move forward when explicitly blocked
        if (step > this.currentStep && moveNext === 'N') {
            return;
        }
        // Validate the destination step before changing currentStep
        switch (step) {
            case 4:
                if (!this.checkSubject()) {
                    return;
                }
                break;
            case 5:
                if (!this.checkSubjectLevel()) {
                    return;
                }
                setTimeout(function () {
                    var _a;
                    (_a = _this.calendarRef) === null || _a === void 0 ? void 0 : _a.calendarApi.render();
                }, 200);
                break;
            case 7:
                if (!this.checkCourseName()) {
                    return;
                }
                this.SessionRequestForm.patchValue({
                    requiresGoogleAccount: true
                });
                break;
            case 8:
                debugger;
                if (isSubmit) {
                    if (!this.sendInvitation())
                        return;
                }
                break;
            case 9:
                debugger;
                this.saveRequest();
                if (this.isAuthenticated) {
                    window.location.href = "my/timetable";
                    this.toastr.success('Request send successfully!');
                    return;
                }
                break;
            case 10:
                debugger;
                if (!this.redireToLoginOrRegistration()) {
                    return;
                }
                break;
        }
        // Validation passed - now move to the requested step
        this.currentStep = step;
        // Track furthest step reached
        if (step - 1 > this.stepMove) {
            this.stepMove = step - 1;
        }
        // Save current progress immediately
        if (step !== 11) {
            localStorage.setItem('currentStep', this.currentStep.toString());
            localStorage.setItem('stepMove', this.stepMove.toString());
        }
        // Save current form data for refresh recovery
        this.saveSessionRequestDraft();
    };
    SessionRequestComponent.prototype.setAgeRange = function (event) {
        this.SessionRequestForm.patchValue({
            isUnder18: event.target.checked
        });
    };
    SessionRequestComponent.prototype.onClassSizeChange = function (event) {
        this.selectedClassSizeValue = Number(event.value);
        this.SessionRequestForm.patchValue({
            maxClassSize: this.selectedClassSizeValue
        });
        this.createEmailFormGroup(this.selectedClassSizeValue);
    };
    SessionRequestComponent.prototype.onSubjectChange = function (event) {
        if (!event) {
            return;
        }
        var selectedOption = event.target.options[event.target.selectedIndex];
        var id = selectedOption.value;
        this.selectedSubjectText = selectedOption.text;
        if (id !== this.selectedSubjectId) {
            this.SessionRequestForm.patchValue({ studyLevelId: '' });
            this.selectedSubjectId = id;
            this.getStudyLevels(id).subscribe();
        }
    };
    SessionRequestComponent.prototype.onLevelChange = function (levelText, levelId) {
        this.selectedLevelId = levelId;
        this.selectedLevelText = levelText;
    };
    SessionRequestComponent.prototype.createTimeSlot = function (data) {
        var slotNo = this.timeSlots.length + 1;
        return this.fb.group({
            slotNo: [slotNo],
            startDate: [
                this.formatLocalDateTime(data.start),
                forms_1.Validators.required
            ],
            endDate: [
                this.formatLocalDateTime(data.end),
                forms_1.Validators.required
            ]
        });
    };
    SessionRequestComponent.prototype.formatLocalDateTime = function (date) {
        var pad = function (value) { return value.toString().padStart(2, '0'); };
        return date.getFullYear() + "-" + pad(date.getMonth() + 1) + "-" + pad(date.getDate()) + "T" + pad(date.getHours()) + ":" + pad(date.getMinutes()) + ":00";
    };
    SessionRequestComponent.prototype.addTimeSlot = function (data) {
        this.timeSlots.push(this.createTimeSlot(data));
    };
    SessionRequestComponent.prototype.removeTimeSlot = function (index) {
        this.timeSlots.removeAt(index);
        this.updateSlotNumbers();
    };
    SessionRequestComponent.prototype.getAllSubject = function () {
        var _this = this;
        return this.parentStudentCourseService
            .getTutorCompanysubjects(this.selectedTutorId)
            .pipe(operators_1.tap(function (success) {
            _this.subjectData = success || [];
        }));
    };
    SessionRequestComponent.prototype.getStudyLevels = function (id) {
        var _this = this;
        if (!id) {
            this.StudyLevels = [];
            return new rxjs_1.Observable(function (observer) {
                observer.next([]);
                observer.complete();
            });
        }
        return this.parentStudentCourseService
            .getTutorCompanyLevelsBySubject(this.selectedTutorId, id)
            .pipe(operators_1.tap(function (success) {
            _this.StudyLevels = success || [];
        }));
    };
    SessionRequestComponent.prototype.getTutorAvailability = function (id) {
        var _this = this;
        this.tutorAvailable = true;
        this.selectedTutorId = id;
        return this.parentStudentCourseService
            .getTutorAvailabilities(id)
            .pipe(operators_1.tap(function (success) {
            if (success) {
                _this.selectedTutorsData = success;
                _this.dbsApprovalStatus =
                    success['dbsApprovalStatus'];
                _this.profileApprovalStatus =
                    success['profileApprovalStatus'];
                _this.hasGoogleAccountLinked =
                    success['hasGoogleAccountLinked'];
                _this.isUnder18Allowed =
                    _this.dbsApprovalStatus === 'Approved';
                _this.SessionRequestForm.patchValue({
                    requiresGoogleAccount: _this.hasGoogleAccountLinked
                });
                localStorage.removeItem('hasGoogleAccountLinked');
            }
        }));
    };
    SessionRequestComponent.prototype.getEventsOnSidebar = function (eventObj, action) {
        if (action === void 0) { action = 'add'; }
        if (action === 'add') {
            var subjectId = this.SessionRequestForm.get('subjectId').value;
            var studyLevelId = this.SessionRequestForm.get('studyLevelId').value;
            if (!subjectId) {
                this.currentStep = 3;
                this.toastr.error('Please select Subject!');
                return;
            }
            if (!studyLevelId) {
                this.currentStep = 4;
                this.toastr.error('Please select Level!');
                return;
            }
        }
        var event = action === 'add' ? eventObj.event : eventObj;
        if (!event) {
            return;
        }
        var exists = this.selectedEvent.some(function (item) {
            return item.extendedProps.custom.date === event.extendedProps.custom.date &&
                item.title === event.title;
        });
        if (exists) {
            if (action === 'add') {
                this.toastr.warning('This event already selected!');
            }
            return;
        }
        if (action === 'add') {
            this.calendarRef.newChange = true;
            this.addTimeSlot(event);
            event.typeOfEvent = 'add';
        }
        event.newStDate = new Date(event.extendedProps.custom.date + " " + event.title.split('-')[0]);
        this.selectedEvent.push(event);
        this.sortLessonForm(action);
    };
    SessionRequestComponent.prototype.deletSelectedEvent = function (event, index, sortingType) {
        var _this = this;
        if (sortingType === void 0) { sortingType = 'yes'; }
        event = event || this.selectedEvent[index];
        if (!event) {
            return;
        }
        $('.loading').show();
        var id = event.extendedProps.custom.date + "-" + event.title;
        var calendarEvent = this.calendarRef.calendarApi.getEventById(id);
        if (calendarEvent) {
            var custom = calendarEvent.extendedProps.custom;
            var restoredEvent = {
                title: calendarEvent.title,
                start: calendarEvent.start,
                end: calendarEvent.end,
                allday: false,
                editable: false,
                custom: __assign({ date: custom.date, fromTime: custom.fromTime, toTime: custom.toTime, type: custom.type, slotType: custom.type === 'weekEvent' ? 0 : custom.slotType, titleClass: 'ava-slot' }, (custom.type === 'weekEvent' ? {
                    selectedWeekIndex: custom.selectedWeekIndex,
                    repeatedDays: custom.repeatedDays,
                    noOfWeek: custom.noOfWeek,
                    recurStart: custom.recurStart,
                    originDate: custom.originDate
                } : {})),
                id: calendarEvent.id
            };
            calendarEvent.remove();
            this.calendarRef.calendarApi.addEvent(restoredEvent);
        }
        this.removeTimeSlot(index);
        this.selectedEvent.splice(index, 1);
        $('.loading').hide();
        this.toastr.success('Event deleted successfully!');
        if (this.selectedEvent.length === 0) {
            this.calendarRef.newChange = true;
            this.setCurrentStep(5);
            setTimeout(function () { return _this.calendarRef.calendarApi.render(); }, 200);
        }
        if (sortingType === 'yes') {
            this.sortLessonForm('delete');
        }
    };
    SessionRequestComponent.prototype.resetCalendar = function () {
        var events = __spreadArray([], this.selectedEvent);
        for (var i = events.length - 1; i >= 0; i--) {
            if (events[i].typeOfEvent === 'add') {
                var index = this.selectedEvent.indexOf(events[i]);
                if (index !== -1) {
                    this.deletSelectedEvent(events[i], index, 'no');
                }
            }
        }
        this.sortLessonForm('delete');
    };
    SessionRequestComponent.prototype.sortLessonForm = function (action) {
        this.selectedEvent.sort(function (a, b) {
            return new Date(a.start).getTime() - new Date(b.start).getTime();
        });
        if (action === 'add' || action === 'delete') {
            this.arrangeSerialNumberOnEvent();
        }
    };
    SessionRequestComponent.prototype.arrangeSerialNumberOnEvent = function () {
        var _this = this;
        var _a;
        if (!((_a = this.calendarRef) === null || _a === void 0 ? void 0 : _a.calendarApi)) {
            return;
        }
        this.selectedEvent.forEach(function (selectedEvent, index) {
            var id = selectedEvent.extendedProps.custom.date + "-" + selectedEvent.title;
            var calendarEvent = _this.calendarRef.calendarApi.getEventById(id);
            if (calendarEvent) {
                var event_1 = calendarEvent.extendedProps.custom.type === 'dateEvent'
                    ? _this.getSingleEvent(calendarEvent, index)
                    : _this.getPatternEvent(calendarEvent, index);
                calendarEvent.remove();
                _this.calendarRef.calendarApi.addEvent(event_1);
            }
        });
        this.calendarRef.calendarApi.render();
    };
    SessionRequestComponent.prototype.getSingleEvent = function (event, index) {
        return {
            title: event.title,
            start: event.start,
            end: event.end,
            allday: false,
            editable: false,
            custom: {
                date: event.extendedProps.custom.date,
                fromTime: event.extendedProps.custom.fromTime,
                toTime: event.extendedProps.custom.toTime,
                type: 'dateEvent',
                slotType: 2,
                titleClass: 'ava-slot slot-active',
                serialNumber: index + 1
            },
            id: event.id
        };
    };
    SessionRequestComponent.prototype.getPatternEvent = function (event, index) {
        return {
            title: event.title,
            start: event.start,
            end: event.end,
            allday: false,
            editable: false,
            id: event.id,
            custom: {
                date: event.extendedProps.custom.date,
                fromTime: event.extendedProps.custom.fromTime,
                toTime: event.extendedProps.custom.toTime,
                type: 'weekEvent',
                selectedWeekIndex: event.extendedProps.custom.selectedWeekIndex,
                repeatedDays: event.extendedProps.custom.repeatedDays,
                noOfWeek: event.extendedProps.custom.noOfWeek,
                recurStart: event.extendedProps.custom.recurStart,
                slotType: 0,
                titleClass: 'ava-slot slot-active',
                originDate: event.extendedProps.custom,
                serialNumber: index + 1
            }
        };
    };
    SessionRequestComponent.prototype.updateSlotNumbers = function () {
        this.timeSlots.controls.forEach(function (control, index) {
            control.get('slotNo').setValue(index + 1, { emitEvent: false });
        });
    };
    SessionRequestComponent.prototype.checkSubject = function () {
        var subjectId = this.SessionRequestForm.get('subjectId').value;
        if (!subjectId) {
            this.toastr.error('Please select subject');
            return false;
        }
        return true;
    };
    SessionRequestComponent.prototype.checkSubjectLevel = function () {
        var studyLevelId = this.SessionRequestForm.get('studyLevelId').value;
        if (!studyLevelId) {
            this.toastr.error('Please select level');
            return false;
        }
        this.selectedLevelId = studyLevelId;
        return true;
    };
    SessionRequestComponent.prototype.checkCourseName = function () {
        var courseName = this.SessionRequestForm.get('name').value;
        if (!courseName) {
            this.toastr.error('Please enter course name!');
            return false;
        }
        return true;
    };
    SessionRequestComponent.prototype.alreadyUser = function () {
        var _this = this;
        var sessionRequestId = localStorage.getItem('sessionRequestId');
        this.settingsService.getIdentitySiteUrl()
            .subscribe(function (success) {
            window.location.href = success + "/Account/Login?returnUrl=" + window.location.origin + "/session-request/" + sessionRequestId + "/" + _this.parentStudentUserType;
        });
    };
    SessionRequestComponent.prototype.createUser = function () {
        $('#aboutYouPage').css('display', 'block');
    };
    SessionRequestComponent.prototype.requestBy = function (userType) {
        this.parentStudentUserType = userType;
    };
    SessionRequestComponent.prototype.redireToLoginOrRegistration = function () {
        var _this = this;
        debugger;
        if (this.isAuthenticated) {
            return false;
        }
        var sessionRequestId = localStorage.getItem('sessionRequestId');
        this.settingsService.getIdentitySiteUrl()
            .subscribe(function (success) {
            window.location.href = success + "/Account/Register?returnUrl=" + window.location.origin + "/session-request/" + sessionRequestId + "/" + _this.parentStudentUserType;
        });
        return true;
    };
    SessionRequestComponent.prototype.getUser = function () {
        var _this = this;
        this.usersService.getMy()
            .subscribe(function (success) {
            var _a;
            _this.user = success;
            if ((_a = _this.user) === null || _a === void 0 ? void 0 : _a.stripeCountry) {
                _this.isSupportedPayout = _this.user.stripeCountry.supportedPayout;
                _this.userStripeCountryId = _this.user.stripeCountry.stripeCountryId;
            }
        });
    };
    SessionRequestComponent.prototype.createEmailFormGroup = function (classSize) {
        debugger;
        var existingEmails = this.inviteEmails ? this.inviteEmails.value : [];
        this.inviteEmails.clear();
        for (var i = 0; i < classSize; i++) {
            this.inviteEmails.push(new forms_1.FormControl(existingEmails[i] || '', forms_1.Validators.email));
        }
    };
    SessionRequestComponent.prototype.sendInvitation = function () {
        debugger;
        if (!this.inviteEmails.valid) {
            $('.loading').hide();
            this.toastr.error('Please enter valid email address!');
            return false;
        }
        if (!this.inviteEmails.value ||
            !this.inviteEmails.value.some(function (x) { return x && x.trim() !== ''; })) {
            $('.loading').hide();
            this.toastr.error('Please enter email address to join session!');
            return false;
        }
        this.addToInvitesByEmails(this.inviteEmails.value);
        return true;
    };
    SessionRequestComponent.prototype.addToInvitesByEmails = function (emailData) {
        var emails = (emailData || [])
            .filter(function (email) { return email && email.trim(); })
            .map(function (email) { return email.trim(); });
        this.SessionRequestForm.patchValue({
            inviteEmails: emails
        });
    };
    SessionRequestComponent.prototype.saveRequest = function () {
        var _this = this;
        $('.loading').show();
        var request = this.SessionRequestForm.getRawValue();
        request.inviteEmails = (request.inviteEmails || [])
            .filter(function (email) { return email && email.trim(); })
            .map(function (email) { return email.trim(); });
        this.parentStudentCourseService
            .saveSessionRequest(request)
            .subscribe(function (response) {
            if (_this.isAuthenticated && _this.requestUserId) {
                _this.coursesService.cleanSessionRequest();
                _this.toastr.success('Your booking request has been submitted!');
                setTimeout(function () { window.location.href = 'my/timetable'; }, 2000);
            }
            else {
                localStorage.setItem('sessionRequestId', response.sessionRequestId);
                _this.SessionRequestForm.patchValue(response);
                _this.saveSessionRequestDraft(response);
            }
            $('.loading').hide();
        }, function (error) {
            $('.loading').hide();
        });
    };
    SessionRequestComponent.prototype.restoreSessionRequestFromStorage = function () {
        var _this = this;
        var _a, _b, _c, _d, _e, _f, _g, _h, _j, _k, _l, _m, _o;
        var storedDraft = localStorage.getItem('sessionRequestDraft');
        if (!storedDraft) {
            return;
        }
        try {
            var draft = JSON.parse(storedDraft);
            var data_1 = draft === null || draft === void 0 ? void 0 : draft.formData;
            if (!data_1) {
                return;
            }
            // Restore complete form
            this.SessionRequestForm.patchValue({
                sessionRequestId: (_a = data_1.sessionRequestId) !== null && _a !== void 0 ? _a : null,
                requestUserId: (_b = data_1.requestUserId) !== null && _b !== void 0 ? _b : null,
                isUnder18: (_c = data_1.isUnder18) !== null && _c !== void 0 ? _c : false,
                maxClassSize: (_d = data_1.maxClassSize) !== null && _d !== void 0 ? _d : 1,
                subjectId: (_e = data_1.subjectId) !== null && _e !== void 0 ? _e : '',
                studyLevelId: (_f = data_1.studyLevelId) !== null && _f !== void 0 ? _f : '',
                name: (_g = data_1.name) !== null && _g !== void 0 ? _g : '',
                description: (_h = data_1.description) !== null && _h !== void 0 ? _h : '',
                tutorId: (_j = data_1.tutorId) !== null && _j !== void 0 ? _j : this.selectedTutorId,
                requiresGoogleAccount: (_k = data_1.requiresGoogleAccount) !== null && _k !== void 0 ? _k : false,
                requestStatus: (_l = data_1.requestStatus) !== null && _l !== void 0 ? _l : 'Pending'
            });
            // Restore SessionRequestId
            if (data_1.sessionRequestId) {
                this.SessionRequestForm.patchValue({
                    sessionRequestId: data_1.sessionRequestId
                });
            }
            // Restore subject
            if (data_1.subjectId) {
                this.selectedSubjectId = data_1.subjectId;
                var subject = this.subjectData.find(function (x) { return x.subjectId === data_1.subjectId ||
                    x.id === data_1.subjectId; });
                if (subject) {
                    this.selectedSubjectText =
                        subject.subjectName ||
                            subject.name ||
                            subject.text ||
                            '';
                }
                // Load levels for the restored subject
                this.getStudyLevels(data_1.subjectId).subscribe(function () {
                    setTimeout(function () {
                        _this.SessionRequestForm.patchValue({
                            studyLevelId: data_1.studyLevelId
                        });
                        _this.selectedLevelId = data_1.studyLevelId;
                        var level = _this.StudyLevels.find(function (x) {
                            return x.studyLevelId === data_1.studyLevelId;
                        });
                        if (level) {
                            _this.selectedLevelText = level.name;
                        }
                    });
                });
            }
            // Restore class size
            this.selectedClassSizeValue =
                Number(data_1.maxClassSize || 1);
            this.SessionRequestForm.patchValue({
                maxClassSize: this.selectedClassSizeValue
            });
            // Restore email controls
            this.inviteEmails.clear();
            if ((_m = data_1.inviteEmails) === null || _m === void 0 ? void 0 : _m.length) {
                data_1.inviteEmails.forEach(function (email) {
                    _this.inviteEmails.push(new forms_1.FormControl(email, forms_1.Validators.email));
                });
            }
            else {
                this.createEmailFormGroup(this.selectedClassSizeValue);
            }
            // Restore time slots
            this.timeSlots.clear();
            if ((_o = data_1.timeSlots) === null || _o === void 0 ? void 0 : _o.length) {
                this.selectedEvent = [];
                data_1.timeSlots.forEach(function (slot, index) {
                    _this.timeSlots.push(_this.fb.group({
                        slotNo: [slot.slotNo],
                        startDate: [slot.startDate, forms_1.Validators.required],
                        endDate: [slot.endDate, forms_1.Validators.required]
                    }));
                    var start = new Date(slot.startDate);
                    var end = new Date(slot.endDate);
                    _this.selectedEvent.push({
                        id: "restore-" + index,
                        title: start.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }) + "-" + end.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }),
                        start: start,
                        end: end,
                        newStDate: start,
                        extendedProps: {
                            custom: {
                                date: start.toISOString().split('T')[0],
                                fromTime: start,
                                toTime: end,
                                type: 'dateEvent',
                                slotType: 2,
                                titleClass: 'ava-slot slot-active',
                                serialNumber: index + 1
                            }
                        }
                    });
                });
            }
            // Restore current step
            if (draft.currentStep != null) {
                this.currentStep = Number(draft.currentStep);
            }
            // Restore step movement
            if (draft.stepMove != null) {
                this.stepMove = Number(draft.stepMove);
            }
            // Calendar is available after component view initialization
            //if (this.timeSlots.length > 0) {
            //    setTimeout(() => {
            //        this.restoreCalendarEventsFromTimeSlots();
            //    }, 5000);
            //}
        }
        catch (error) {
            console.error('Unable to restore session request draft.', error);
        }
    };
    SessionRequestComponent.prototype.saveSessionRequestDraft = function (data) {
        var formData = data || this.SessionRequestForm.getRawValue();
        var draft = {
            sessionRequestId: formData.sessionRequestId,
            formData: formData,
            currentStep: this.currentStep,
            stepMove: this.stepMove
        };
        localStorage.setItem('sessionRequestDraft', JSON.stringify(draft));
    };
    __decorate([
        core_1.ViewChild('calendarRef', { static: false }),
        __metadata("design:type", calender_scheduler_component_1.CalenderSchedulerComponent)
    ], SessionRequestComponent.prototype, "calendarRef", void 0);
    SessionRequestComponent = __decorate([
        core_1.Component({
            selector: 'app-session-request',
            templateUrl: './session-request.component.html',
            styleUrls: ['./session-request.component.css', '../../../../../wwwroot/lib/assets/css/app.css']
        }),
        __metadata("design:paramtypes", [forms_1.FormBuilder,
            ngx_toastr_1.ToastrService,
            services_1.ParentStudentCoursesService,
            services_1.CoursesService,
            services_1.UsersService,
            services_1.SettingsService])
    ], SessionRequestComponent);
    return SessionRequestComponent;
}());
exports.SessionRequestComponent = SessionRequestComponent;
//# sourceMappingURL=session-request.component.js.map