export class ClassSession {
    classSessionId: string;
    ownerId: string;
    requiresGoogleAccount: boolean;
    name: string;
    subjectId: string;
    subjectCategoryId: string;
    studyLevelId: string;
    maxPersons: number;
    isUnder16: boolean;
    type: number;
    lessonDescriptionBody: string;
    startDate: Date;
    endDate: Date;
    startDateDate: Date;
    startDateTime: Date;
    detailsDuration: number;
    scheduleType: string;
    scheduleEndDate?: Date;
    pricePerPerson: number;
    ended: boolean;
    complete: boolean;
    started: boolean;

    studentFees: number;
    standingOutFees: number;
    //tutorEarnings: number;
    earningsPaid: boolean;
    paymentStatus: string;
    vendorEarningAmount: number;

    sessionAttendeesCount: number;
    disableDateEdit: boolean = false;

    baseTutorDirectoryId: string; 

    sessionDirectoryName: string; 
    sessionDirectoryId: string; 
    baseStudentDirectoryId: string; 
    sharedStudentDirectoryId: string; 
    masterStudentDirectoryName: string; 
    masterStudentDirectoryId: string; 

    totalMinute: number;
    attendeesCount: number;
    totalBillableMinutes: number;
    tierRate: number;
    totalBillableAmount: number;
    isPaid: boolean;

  
    classSessions: [];
    subscriptionId: any;

    constructor() { this.isUnder16 = false; this.scheduleType = 'Never'; }
}
export class WeeklyBillingSummary {
    month: string;
    weekStartDate: Date;
    weekEndDate: Date;
    numberOfSession: number;
    numberOfAttendees: number;
    minuteUsed: number;
    costs: number;
    isPaid: boolean;
    paymentCollectionDate: Date | null;
}
export class SessionRequestList {
    sessionRequestId: string;

    name: string;
    description: string;

    requestUserId: string;
    requestUserName: string;
    requestUserEmail : string;
    requestUserContactNo : string;

    tutorId: string;
    tutorName: string;

    companyId: string;

    subjectId: string;
    subjectName: string;

    studyLevelId: string;
    studyLevelName: string;

    isUnder18: boolean;
    maxClassSize: number;

    requiresGoogleAccount: boolean = true;
    requestStatus: string;
    pricePerPerson: number;

    inviteEmails: string[] = [];
    timeSlots: TimeSlot[] = [];

    constructor() {
        this.isUnder18 = false;
    }
}

export class TimeSlot {
    slotNo: number;
    startDate: Date;
    endDate: Date;
}
