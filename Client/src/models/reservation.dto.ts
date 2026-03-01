export interface CreateReservationDto {
  trainerName: string;
  date: string;
  startTime: string;
}

export interface UpdateReservationDto {
  date: string;
  startTime: string;
}

export interface ReservationDto {
  id: number;
  trainerName: string;
  date: string;
  startTime: string;
  endTime: string;
  createdAtUtc: string;
}