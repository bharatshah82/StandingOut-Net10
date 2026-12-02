import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ServiceHelper } from '../helpers/index';
import { SubscriptionFeatures } from '../models/index';

@Injectable()
export class CommonCodeService {

    constructor(private http: HttpClient) {

    }
    serviceHelper: ServiceHelper = new ServiceHelper();  
    getSubscriptionFeatures(): Observable<SubscriptionFeatures> {
        return this.http.get<SubscriptionFeatures>(this.serviceHelper.baseApi + '/api/subscriptionFeatures/getSubscriptionFeatures', { headers: this.serviceHelper.buildHeader() });
    }
    getSubscriptionFeaturesBySubscriptonId(id: string): Observable<SubscriptionFeatures> {
        return this.http.get<SubscriptionFeatures>(this.serviceHelper.baseApi + '/api/subscriptionFeatures/getSubscriptionFeatures/' + id, { headers: this.serviceHelper.buildHeader() });
    }
}