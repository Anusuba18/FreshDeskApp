import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { timeout } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class FreshdeskService {

  // private baseUrl = '/freshdesk/api/v2';
  private baseUrl = 'http://localhost:5050/api/tickets';


  private headers = new HttpHeaders({
    Authorization: 'Basic ' + btoa('9pXAt4x24neQSARrKjqs:x'),
    'Content-Type': 'application/json'
  });

  constructor(private http: HttpClient) {}


getTickets() {
  return this.http.get<any[]>(this.baseUrl);
}

createTicket(ticket:any) {
  return this.http.post(this.baseUrl, ticket);
}

updateTicket(id: number, data: any) {
  return this.http.put(`${this.baseUrl}/${id}`, data);
}

deleteTicket(id: number) {
  return this.http.delete(`${this.baseUrl}/${id}`);
}

getTicketById(id: number) {
  return this.http.get<any>(`${this.baseUrl}/${id}`);
}

getTicketsByEmail(email:string) {
  return this.http.get(`${this.baseUrl}/by-email/${email}`);
}
















//   getTickets() {
//     return this.http.get<any[]>(
//       `${this.baseUrl}/tickets?order_by=created_at&order_type=desc`,
//       { headers: this.headers }
//     );
//   }

//   createTicket(ticket: any) {
//   return this.http.post(
//     `${this.baseUrl}/tickets`,
//     ticket,
//     { headers: this.headers }
//   ).pipe(timeout(15000));
// }


//   updateTicket(id: number, data: any) {
//     return this.http.put(
//       `${this.baseUrl}/tickets/${id}`,
//       data,
//       { headers: this.headers }
//     );
//   }

//   deleteTicket(id: number) {
//     return this.http.delete(
//       `${this.baseUrl}/tickets/${id}`,
//       { headers: this.headers }
//     );
//   }
}
