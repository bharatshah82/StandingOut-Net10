export class SessionDocument {
    id: string;
    name: string;
    mimeType: string;
    isChecked: boolean;
    assessmentTagId: string;
}

export class AssessmentTag {
    assessmentTagId: string;
    folderName: string;
    fileId: string;
    documentTitle: string;
    courseCode: string;
    moduleLeader: string;
    sharedDate: string;
    completionDate: string;
    
}
export class AssessmentResult {
    GoogleFilePermissionId: string;
    courseName: string;
    courseId: string;

    studyLevelName: string;
    studyLevelId: string;

    sessionName: string;
    classSessionId: string;

    startDate: Date;

    studentName: string;
    studentUserId: string;

    fileId: string;
    

    assessmentTagId: string;
    assessmentName: string;
    courseCode : string;
    completionDate : Date;
    sharedDate : Date;

    tutorName: string;
    tutorUserId: string;

    assessmentId?: string;
    submitedDate?: string;
    assessmentStatus?: string;
    grade?: string;
    mark?: number;
    isEdit: boolean = false;
}
export class AssessmentFile {
    fileId: string;
    name: string;
    mimeType: string;
    webContentLink: string;  
}
export class ConfirmAssessment {
    assessmentId: string;
    grade: string;
    mark: number;
    isEdit: boolean = false;
}