import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LoadRequest, Order } from './shared/models';

@Injectable({ providedIn: 'root' })
export class RecordsService {
  private base = '/api/records';
  constructor(private http: HttpClient) {}
  load(loadOptions: LoadRequest) {
    // Your controller returns DevExtreme LoadResult (data, totalCount, etc.)
    return this.http.post<Order>(`${this.base}/load`, loadOptions);
  }
}
