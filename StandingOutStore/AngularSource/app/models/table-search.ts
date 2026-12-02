export class TableSearch {
    take: number;
    search: string;
    page: number = 1;
    totalPages: number = 1;
    sortType: string;
    order: string;
    startDate?: Date;
    endDate?: Date;
    filter: string;
}
export class AssessmentSearch {
    search?: string;
    courseName?: string;
    sessionName?: string;
    studyLevelName?: string;
    tutorName?: string;
    studentName: string;
    assessmentStatus?: string;
    startDate?: Date;
    submitedDate?: Date;

    take: number;
    page: number = 1;
    totalPages: number = 1;
    sortType: string;
    order: string;
    filter: string;
}