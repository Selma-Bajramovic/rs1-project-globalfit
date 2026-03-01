import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AccountService } from '../../core/services/account.service';
import { TrainingReservationsService } from '../../core/services/training-reservations.service';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';

type MyReservation = {
  id: number;
  trainerName: string;
  date: string;
  startTime: string;
  endTime: string;
  createdAtUtc: string;
};

@Component({
  selector: 'app-dashboard',
  imports: [LocalDatePipe],
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {
  private router = inject(Router);
  protected accountService = inject(AccountService);
  private trainingReservationsService = inject(TrainingReservationsService);

  protected nextReservation = signal<MyReservation | null>(null);
  protected loading = signal(true);

  ngOnInit(): void {
    this.trainingReservationsService.getMyReservations().subscribe({
      next: items => {
        const now = new Date();
        const upcoming = (items || [])
          .filter(r => new Date(`${r.date}T${r.startTime}:00`) > now)
          .sort((a, b) =>
            new Date(`${a.date}T${a.startTime}:00`).getTime() -
            new Date(`${b.date}T${b.startTime}:00`).getTime()
          );
        this.nextReservation.set(upcoming[0] ?? null);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  goTo(path: string): void {
    this.router.navigateByUrl(path);
  }
}