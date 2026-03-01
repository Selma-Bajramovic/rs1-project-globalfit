import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateReservationDto, UpdateReservationDto, ReservationDto } from '../../models/reservation.dto';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TrainingReservationsService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/TrainingReservations`;

  getReservedSlots(trainerName: string, date: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/reserved`, {
      params: { trainerName, date }
    });
  }

  getMyReservations(): Observable<ReservationDto[]> {
    return this.http.get<ReservationDto[]>(`${this.apiUrl}/my`);
  }

  createReservation(dto: CreateReservationDto): Observable<any> {
    return this.http.post(`${this.apiUrl}`, dto);
  }

  updateReservation(id: number, dto: UpdateReservationDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, dto);
  }

  cancelReservation(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}