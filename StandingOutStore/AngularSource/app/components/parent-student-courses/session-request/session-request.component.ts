import { Component, OnInit, ViewChild } from '@angular/core';
import { FormArray, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import * as $ from 'jquery';
import { Observable, forkJoin } from 'rxjs';
import { map, tap } from 'rxjs/operators';

import { ParentStudentCoursesService, SettingsService, UsersService, CoursesService } from '../../../services';
import { UserDetail } from '../../../models';
import { CalenderSchedulerComponent } from '../../calender-scheduler/calender-scheduler.component';


declare var isAuthenticated: any;
declare var requestUserId: any;
declare var isRequestSend: any;

@Component({
    selector: 'app-session-request',
    templateUrl: './session-request.component.html',
    styleUrls: ['./session-request.component.css', '../../../../../wwwroot/lib/assets/css/app.css']
})
export class SessionRequestComponent implements OnInit {
    @ViewChild('calendarRef', { static: false }) calendarRef: CalenderSchedulerComponent;

    isAuthenticated = isAuthenticated;
    requestUserId = requestUserId;
    isRequestSend = isRequestSend;

    SessionRequestForm: FormGroup;
    timeSlots: FormArray;
    inviteEmails: FormArray;

    subjectData: any[] = [];
    StudyLevels: any[] = [];
    selectedTutorsData: any = {};

    selectedTutorId = '';
    selectedSubjectId = '';
    selectedSubjectText: string;
    selectedLevelId = '';
    selectedLevelText: string;

    selectedClassSizeValue = 1;
    maxSizeOfClass = 0;

    selectedEvent: any[] = [];

    currentStep = 1;
    stepMove = 0;

    showAvailabilityPopup = false;
    editSlot = false;

    tutorAvailable = false;
    isUnder18Allowed = false;
    isOver18Allowed = true;
    hasGoogleAccountLinked = false;

    dbsApprovalStatus: string;
    profileApprovalStatus: string;

    allowedPrivateLesson = -1;
    allowedPublicLesson = -1;

    courseId = '';
    editedCourse: any = null;

    isSupportedPayout = true;
    userStripeCountryId: string = null;

    conversionPercent = 0;
    conversionFlat = 0;

    CompanycompanyCourseFormSubmitted = false;

    user: UserDetail = null;
    parentStudentUserType = 'student';

    validationMsgs = {
        emailAddress: [
            { type: 'email', message: 'Enter a valid email' }
        ]
    };



    get SessionRequestFormControls() {
        return this.SessionRequestForm.controls;
    }

    get emailFormData() {
        return this.inviteEmails;
    }

    constructor(
        private fb: FormBuilder,
        private toastr: ToastrService,
        private parentStudentCourseService: ParentStudentCoursesService,
        private coursesService: CoursesService,
        private usersService: UsersService,
        private settingsService: SettingsService
    ) { }

    ngOnInit(): void {

        if (this.isRequestSend) {
           
            this.toastr.success('Your booking request has been submitted!');
            setTimeout(() => {
                this.coursesService.cleanSessionRequest();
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

        forkJoin({
            subjects: this.getAllSubject(),
            availability: this.getTutorAvailability(this.selectedTutorId),
            subscription: this.loadTutorSubscriptionFeatures()
        }).subscribe({
            next: () => {
                this.restoreSessionRequestFromStorage();
                $('.loading').hide();
            },
            error: error => {
                console.error('Error loading session request data.', error);
                $('.loading').hide();
            }
        });

        if (this.isAuthenticated === 'True') {
            this.getUser();
        }
    }

    private initializeForm(): void {
        this.SessionRequestForm = this.fb.group({
            sessionRequestId: [null],
            requestUserId: [requestUserId],
            isUnder18: [false, Validators.required],
            maxClassSize: [this.selectedClassSizeValue, Validators.required],
            subjectId: ['', Validators.required],
            studyLevelId: ['', Validators.required],
            timeSlots: this.fb.array([]),
            name: ['', [Validators.required, Validators.maxLength(60)]],
            description: ['', Validators.maxLength(999)],
            inviteEmails: this.fb.array([]),
            tutorId: [this.selectedTutorId],
            requiresGoogleAccount: [false],
            requestStatus: ['Pending']
        });

        this.timeSlots = this.SessionRequestForm.get('timeSlots') as FormArray;
        this.inviteEmails = this.SessionRequestForm.get('inviteEmails') as FormArray;
        this.createEmailFormGroup(this.selectedClassSizeValue);
    }


    private updateCurrentStepFromStorage(): void {
        const storedStep = localStorage.getItem('currentStep');
        const storedStepMove = localStorage.getItem('stepMove');

        if (storedStep !== null) {
            this.currentStep = Number(storedStep);
        }

        if (storedStepMove !== null) {
            this.stepMove = Number(storedStepMove);
        }
    }
    private loadTutorSubscriptionFeatures(): Observable<any> {
        return this.parentStudentCourseService
            .getSubScriptionFeatureByTutor(this.selectedTutorId)
            .pipe(
                tap(res => {
                    this.maxSizeOfClass =
                        res?.tutorDashboard_CreateLesson_Session_MaxPersons ?? 0;

                    this.allowedPrivateLesson =
                        res?.tutorDashboard_CreateCourse_PrivateLessonCount ?? -1;

                    this.allowedPublicLesson =
                        res?.tutorDashboard_CreateCourse_PublicLessonCount ?? -1;
                })
            );
    }

    setCurrentStep(step: number, moveNext = 'Y', isSubmit = true): void {
        console.log("Step Click:", step);
        const scrollTo = $('#scroolHere');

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
        if (this.calendarRef?.newChange && this.currentStep === 5 && !isSubmit) {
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

                setTimeout(() => {
                    this.calendarRef?.calendarApi.render();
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
    }

    setAgeRange(event: any): void {
        this.SessionRequestForm.patchValue({
            isUnder18: event.target.checked
        });
    }

    onClassSizeChange(event: any): void {

        this.selectedClassSizeValue = Number(event.value);

        this.SessionRequestForm.patchValue({
            maxClassSize: this.selectedClassSizeValue
        });
        this.createEmailFormGroup(this.selectedClassSizeValue);
    }

    onSubjectChange(event: any): void {
        if (!event) {
            return;
        }

        const selectedOption = event.target.options[event.target.selectedIndex];
        const id = selectedOption.value;

        this.selectedSubjectText = selectedOption.text;

        if (id !== this.selectedSubjectId) {
            this.SessionRequestForm.patchValue({ studyLevelId: '' });
            this.selectedSubjectId = id;
            this.getStudyLevels(id).subscribe();
        }
    }

    onLevelChange(levelText: string, levelId: string): void {
        this.selectedLevelId = levelId;
        this.selectedLevelText = levelText;
    }

    createTimeSlot(data: any): FormGroup {
        const slotNo = this.timeSlots.length + 1;

        return this.fb.group({
            slotNo: [slotNo],
            startDate: [
                this.formatLocalDateTime(data.start),
                Validators.required
            ],
            endDate: [
                this.formatLocalDateTime(data.end),
                Validators.required
            ]
        });
    }
    private formatLocalDateTime(date: Date): string {
        const pad = (value: number) => value.toString().padStart(2, '0');

        return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:00`;
    }

    addTimeSlot(data: any): void {
        this.timeSlots.push(this.createTimeSlot(data));
    }

    removeTimeSlot(index: number): void {
        this.timeSlots.removeAt(index);
        this.updateSlotNumbers();
    }

    getAllSubject(): Observable<any> {
        return this.parentStudentCourseService
            .getTutorCompanysubjects(this.selectedTutorId)
            .pipe(
                tap(success => {
                    this.subjectData = success || [];
                })
            );
    }

    getStudyLevels(id: string): Observable<any> {
        if (!id) {
            this.StudyLevels = [];
            return new Observable(observer => {
                observer.next([]);
                observer.complete();
            });
        }

        return this.parentStudentCourseService
            .getTutorCompanyLevelsBySubject(this.selectedTutorId, id)
            .pipe(
                tap(success => {
                    this.StudyLevels = success || [];
                })
            );
    }

    getTutorAvailability(id: string): Observable<any> {
        this.tutorAvailable = true;
        this.selectedTutorId = id;

        return this.parentStudentCourseService
            .getTutorAvailabilities(id)
            .pipe(
                tap(success => {
                    if (success) {
                        this.selectedTutorsData = success;

                        this.dbsApprovalStatus =
                            success['dbsApprovalStatus'];

                        this.profileApprovalStatus =
                            success['profileApprovalStatus'];

                        this.hasGoogleAccountLinked =
                            success['hasGoogleAccountLinked'];

                        this.isUnder18Allowed =
                            this.dbsApprovalStatus === 'Approved';

                        this.SessionRequestForm.patchValue({
                            requiresGoogleAccount:
                                this.hasGoogleAccountLinked
                        });

                        localStorage.removeItem('hasGoogleAccountLinked');
                    }
                })
            );
    }

    getEventsOnSidebar(eventObj: any, action = 'add'): void {
        if (action === 'add') {
            const subjectId = this.SessionRequestForm.get('subjectId').value;
            const studyLevelId = this.SessionRequestForm.get('studyLevelId').value;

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

        const event = action === 'add' ? eventObj.event : eventObj;

        if (!event) {
            return;
        }

        const exists = this.selectedEvent.some(item =>
            item.extendedProps.custom.date === event.extendedProps.custom.date &&
            item.title === event.title
        );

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

        event.newStDate = new Date(
            `${event.extendedProps.custom.date} ${event.title.split('-')[0]}`
        );

        this.selectedEvent.push(event);
        this.sortLessonForm(action);
    }

    deletSelectedEvent(event: any, index: number, sortingType = 'yes'): void {
        event = event || this.selectedEvent[index];

        if (!event) {
            return;
        }

        $('.loading').show();

        const id = `${event.extendedProps.custom.date}-${event.title}`;
        const calendarEvent = this.calendarRef.calendarApi.getEventById(id);

        if (calendarEvent) {
            const custom = calendarEvent.extendedProps.custom;
            const restoredEvent = {
                title: calendarEvent.title,
                start: calendarEvent.start,
                end: calendarEvent.end,
                allday: false,
                editable: false,
                custom: {
                    date: custom.date,
                    fromTime: custom.fromTime,
                    toTime: custom.toTime,
                    type: custom.type,
                    slotType: custom.type === 'weekEvent' ? 0 : custom.slotType,
                    titleClass: 'ava-slot',
                    ...(custom.type === 'weekEvent' ? {
                        selectedWeekIndex: custom.selectedWeekIndex,
                        repeatedDays: custom.repeatedDays,
                        noOfWeek: custom.noOfWeek,
                        recurStart: custom.recurStart,
                        originDate: custom.originDate
                    } : {})
                },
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
            setTimeout(() => this.calendarRef.calendarApi.render(), 200);
        }

        if (sortingType === 'yes') {
            this.sortLessonForm('delete');
        }
    }

    resetCalendar(): void {
        const events = [...this.selectedEvent];

        for (let i = events.length - 1; i >= 0; i--) {
            if (events[i].typeOfEvent === 'add') {
                const index = this.selectedEvent.indexOf(events[i]);
                if (index !== -1) {
                    this.deletSelectedEvent(events[i], index, 'no');
                }
            }
        }

        this.sortLessonForm('delete');
    }

    sortLessonForm(action: string): void {
        this.selectedEvent.sort((a, b) =>
            new Date(a.start).getTime() - new Date(b.start).getTime()
        );

        if (action === 'add' || action === 'delete') {
            this.arrangeSerialNumberOnEvent();
        }
    }

    arrangeSerialNumberOnEvent(): void {
        if (!this.calendarRef?.calendarApi) {
            return;
        }

        this.selectedEvent.forEach((selectedEvent, index) => {
            const id = `${selectedEvent.extendedProps.custom.date}-${selectedEvent.title}`;
            const calendarEvent = this.calendarRef.calendarApi.getEventById(id);

            if (calendarEvent) {
                const event = calendarEvent.extendedProps.custom.type === 'dateEvent'
                    ? this.getSingleEvent(calendarEvent, index)
                    : this.getPatternEvent(calendarEvent, index);

                calendarEvent.remove();
                this.calendarRef.calendarApi.addEvent(event);
            }
        });

        this.calendarRef.calendarApi.render();
    }
    getSingleEvent(event: any, index: number): any {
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
    }

    getPatternEvent(event: any, index: number): any {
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
    }

    updateSlotNumbers(): void {
        this.timeSlots.controls.forEach((control, index) => {
            control.get('slotNo').setValue(index + 1, { emitEvent: false });
        });
    }

    checkSubject(): boolean {
        const subjectId = this.SessionRequestForm.get('subjectId').value;

        if (!subjectId) {
            this.toastr.error('Please select subject');
            return false;
        }

        return true;
    }

    checkSubjectLevel(): boolean {
        const studyLevelId = this.SessionRequestForm.get('studyLevelId').value;

        if (!studyLevelId) {
            this.toastr.error('Please select level');
            return false;
        }

        this.selectedLevelId = studyLevelId;
        return true;
    }

    checkCourseName(): boolean {
        const courseName = this.SessionRequestForm.get('name').value;

        if (!courseName) {
            this.toastr.error('Please enter course name!');
            return false;
        }

        return true;
    }
    alreadyUser(): void {

        let sessionRequestId = localStorage.getItem('sessionRequestId');
        this.settingsService.getIdentitySiteUrl()
            .subscribe(success => {
                window.location.href = `${success}/Account/Login?returnUrl=${window.location.origin}/session-request/${sessionRequestId}/${this.parentStudentUserType}`;
            });
    }

    createUser(): void {
        $('#aboutYouPage').css('display', 'block');
    }

    requestBy(userType: string): void {
        this.parentStudentUserType = userType;
    }

    redireToLoginOrRegistration(): boolean {
        debugger;
        if (this.isAuthenticated) {
            return false;
        }
        let sessionRequestId = localStorage.getItem('sessionRequestId');
        this.settingsService.getIdentitySiteUrl()
            .subscribe(success => {
                window.location.href = `${success}/Account/Register?returnUrl=${window.location.origin}/session-request/${sessionRequestId}/${this.parentStudentUserType}`;
            });

        return true;
    }

    getUser(): void {
        this.usersService.getMy()
            .subscribe(success => {
                this.user = success;

                if (this.user?.stripeCountry) {
                    this.isSupportedPayout = this.user.stripeCountry.supportedPayout;
                    this.userStripeCountryId = this.user.stripeCountry.stripeCountryId;
                }
            });
    }

    createEmailFormGroup(classSize: number): void {
        debugger;
        const existingEmails = this.inviteEmails ? this.inviteEmails.value : [];

        this.inviteEmails.clear();

        for (let i = 0; i < classSize; i++) {
            this.inviteEmails.push(
                new FormControl(existingEmails[i] || '', Validators.email)
            );
        }
    }

    sendInvitation(): boolean {
        debugger;
        if (!this.inviteEmails.valid) {
            $('.loading').hide();
            this.toastr.error('Please enter valid email address!');
            return false;
        }
        if (!this.inviteEmails.value ||
            !this.inviteEmails.value.some(x => x && x.trim() !== '')) {
            $('.loading').hide();
            this.toastr.error('Please enter email address to join session!');
            return false;
        }

        this.addToInvitesByEmails(this.inviteEmails.value);
        return true;
    }

    addToInvitesByEmails(emailData: string[]): void {
        const emails = (emailData || [])
            .filter(email => email && email.trim())
            .map(email => email.trim());

        this.SessionRequestForm.patchValue({
            inviteEmails: emails
        });

    }

    saveRequest(): void {
        $('.loading').show();

        const request = this.SessionRequestForm.getRawValue();
        request.inviteEmails = (request.inviteEmails || [])
            .filter((email: string) => email && email.trim())
            .map((email: string) => email.trim());


        this.parentStudentCourseService
            .saveSessionRequest(request)
            .subscribe(
                response => {

                    if (this.isAuthenticated && this.requestUserId) {
                        this.coursesService.cleanSessionRequest();
                        this.toastr.success('Your booking request has been submitted!');
                        setTimeout(() => {window.location.href = 'my/timetable';}, 2000);
                    }
                    else {

                        localStorage.setItem('sessionRequestId', response.sessionRequestId);
                        this.SessionRequestForm.patchValue(response);
                        this.saveSessionRequestDraft(response);
                    }
                    $('.loading').hide();
                },
                error => {
                    $('.loading').hide();
                }
            );
    }
    private restoreSessionRequestFromStorage(): void {
        const storedDraft = localStorage.getItem('sessionRequestDraft');

        if (!storedDraft) {
            return;
        }

        try {
            const draft = JSON.parse(storedDraft);
            const data = draft?.formData;

            if (!data) {
                return;
            }

            // Restore complete form
            this.SessionRequestForm.patchValue({
                sessionRequestId: data.sessionRequestId ?? null,
                requestUserId: data.requestUserId ?? null,
                isUnder18: data.isUnder18 ?? false,
                maxClassSize: data.maxClassSize ?? 1,
                subjectId: data.subjectId ?? '',
                studyLevelId: data.studyLevelId ?? '',
                name: data.name ?? '',
                description: data.description ?? '',
                tutorId: data.tutorId ?? this.selectedTutorId,
                requiresGoogleAccount: data.requiresGoogleAccount ?? false,
                requestStatus: data.requestStatus ?? 'Pending'
            });

            // Restore SessionRequestId
            if (data.sessionRequestId) {
                this.SessionRequestForm.patchValue({
                    sessionRequestId: data.sessionRequestId
                });
            }

            // Restore subject
            if (data.subjectId) {
                this.selectedSubjectId = data.subjectId;

                const subject = this.subjectData.find(
                    x => x.subjectId === data.subjectId ||
                        x.id === data.subjectId
                );

                if (subject) {
                    this.selectedSubjectText =
                        subject.subjectName ||
                        subject.name ||
                        subject.text ||
                        '';
                }

                // Load levels for the restored subject
                this.getStudyLevels(data.subjectId).subscribe(() => {

                    setTimeout(() => {

                        this.SessionRequestForm.patchValue({
                            studyLevelId: data.studyLevelId
                        });

                        this.selectedLevelId = data.studyLevelId;

                        const level = this.StudyLevels.find(x =>
                            x.studyLevelId === data.studyLevelId
                        );

                        if (level) {
                            this.selectedLevelText = level.name;
                        }

                    });
                });
            }

            // Restore class size
            this.selectedClassSizeValue =
                Number(data.maxClassSize || 1);

            this.SessionRequestForm.patchValue({
                maxClassSize: this.selectedClassSizeValue
            });

            // Restore email controls
            this.inviteEmails.clear();

            if (data.inviteEmails?.length) {
                data.inviteEmails.forEach((email: string) => {
                    this.inviteEmails.push(
                        new FormControl(
                            email,
                            Validators.email
                        )
                    );
                });
            } else {
                this.createEmailFormGroup(
                    this.selectedClassSizeValue
                );
            }

            // Restore time slots
            this.timeSlots.clear();

            if (data.timeSlots?.length) {

                this.selectedEvent = [];

                data.timeSlots.forEach((slot: any, index: number) => {

                    this.timeSlots.push(
                        this.fb.group({
                            slotNo: [slot.slotNo],
                            startDate: [slot.startDate, Validators.required],
                            endDate: [slot.endDate, Validators.required]
                        })
                    );

                    const start = new Date(slot.startDate);
                    const end = new Date(slot.endDate);

                    this.selectedEvent.push({
                        id: `restore-${index}`,
                        title: `${start.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}-${end.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}`,
                        start,
                        end,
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

        } catch (error) {
            console.error(
                'Unable to restore session request draft.',
                error
            );
        }
    }
    private saveSessionRequestDraft(data?: any): void {

        const formData = data || this.SessionRequestForm.getRawValue();

        const draft = {
            sessionRequestId: formData.sessionRequestId,
            formData: formData,
            currentStep: this.currentStep,
            stepMove: this.stepMove
        };

        localStorage.setItem(
            'sessionRequestDraft',
            JSON.stringify(draft)
        );
    }
}
