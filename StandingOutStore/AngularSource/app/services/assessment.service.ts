import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ServiceHelper } from '../helpers/index';
import { PagedList, AssessmentTag, ConfirmAssessment, AssessmentResult } from '../models/index';

@Injectable({
  providedIn: 'root'
})
export class AssessmentService {

    constructor(private http: HttpClient) {}

    serviceHelper: ServiceHelper = new ServiceHelper();  
    
    upsertAssessmentTag(tag: any): Observable<string> {
        return this.http.post<string>(this.serviceHelper.baseApi + '/api/sessionDocuments/upsertAssessmentTag', tag, { headers: this.serviceHelper.buildHeader() });
    }
    getAssessmentTagById(id: string): Observable<AssessmentTag[]> {
        return this.http.get<AssessmentTag[]>(this.serviceHelper.baseApi + '/api/sessionDocuments/getAssessmentTagById/' + id, { headers: this.serviceHelper.buildHeader() });
    }
    getAssessmentTag(id: string, type: string): Observable<AssessmentTag[]> {
        return this.http.get<AssessmentTag[]>(this.serviceHelper.baseApi + `/api/sessionDocuments/getAssessmentTag/${id}/` + type, { headers: this.serviceHelper.buildHeader() });
    }
    removeAssessmentTagByFileId(id: string): Observable<string> {
        return this.http.delete<string>(this.serviceHelper.baseApi + '/api/sessionDocuments/removeAssessmentTagByFileId/' + id, { headers: this.serviceHelper.buildHeader() });
    }
    getAssessments(searchParams): Observable<PagedList<AssessmentResult>> {
        return this.http.post<PagedList<AssessmentResult>>(this.serviceHelper.baseApi + '/api/sessionDocuments/getAssessments', searchParams, { headers: this.serviceHelper.buildHeader() });
    }
    getAssessmentFile(id: string, fileId: string): Observable<any> {
        return this.http.get<any>(this.serviceHelper.baseApi + `/api/sessionDocuments/getAssessmentFile/${id}/${fileId}`, { headers: this.serviceHelper.buildHeader() });
    }
    submitAssessment(id: string, fileId: string): Observable<any> {
        return this.http.get<any>(this.serviceHelper.baseApi + `/api/sessionDocuments/submitAssessment/${id}/${fileId}`,  { headers: this.serviceHelper.buildHeader() });
    }
    confirmAssessment(confirmAssessment: ConfirmAssessment,): Observable<any> {
        return this.http.post<any>(this.serviceHelper.baseApi + '/api/sessionDocuments/confirmAssessment', confirmAssessment, { headers: this.serviceHelper.buildHeader() });
    }
}
