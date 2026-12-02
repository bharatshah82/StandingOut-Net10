import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ServiceHelper } from '../helpers/index';
import { Subject, PagedList, SearchOption, VoucherCode } from '../models/index';

@Injectable()
export class VoucherService {

    constructor(private http: HttpClient) {

    }
    serviceHelper: ServiceHelper = new ServiceHelper();

    getById(id: string): Observable<VoucherCode> {
        return this.http.get<VoucherCode>(this.serviceHelper.baseApi + '/api/voucher/getById/' + id, { headers: this.serviceHelper.buildHeader() });
    }

    getPaged(searchParams): Observable<PagedList<any>> {
        return this.http.post<PagedList<any>>(this.serviceHelper.baseApi + '/api/voucher/paged', searchParams, { headers: this.serviceHelper.buildHeader() });
    }

    createOrUpdate(model): Observable<VoucherCode> {
        console.log(model);
        return this.http.post<VoucherCode>(this.serviceHelper.baseApi + '/api/voucher', model, { headers: this.serviceHelper.buildHeader() });
    }
    delete(id: string): Observable<VoucherCode> {
        return this.http.delete<VoucherCode>(this.serviceHelper.baseApi + '/api/voucher/' + id, { headers: this.serviceHelper.buildHeader() });
    }

}