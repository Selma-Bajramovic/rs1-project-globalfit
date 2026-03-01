import { Component, CUSTOM_ELEMENTS_SCHEMA, ElementRef, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastService } from '../../core/services/toast.service';
import { TrainingReservationsService } from '../../core/services/training-reservations.service';

type Slot = { label: string; value: string };

@Component({
  selector: 'app-training',
  standalone: true,
  imports: [CommonModule, FormsModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  templateUrl: './training.html'
})
export class Training {
  private toast = inject(ToastService);
  private reservationService = inject(TrainingReservationsService);

  @ViewChild('trainerSwiper', { static: false })
  trainerSwiper!: ElementRef<any>;

  tomorrow = new Date(new Date().setDate(new Date().getDate() + 1))
    .toISOString()
    .split('T')[0];

  trainers: string[] = ['Ana Ivanović', 'Petar Sučić', 'Ema Marić'];

  allSlots: Slot[] = this.buildHourlySlots(8, 18);
  availableSlots: Slot[] = [...this.allSlots];

  selectedTrainer = '';
  selectedDate = '';
  selectedTime = '';

  trainerError = '';
  dateError = '';
  timeError = '';

  nextTrainer(): void {
    this.trainerSwiper?.nativeElement?.swiper?.slideNext();
  }

  prevTrainer(): void {
    this.trainerSwiper?.nativeElement?.swiper?.slidePrev();
  }

  onModalChange(isOpen: boolean): void {
    if (!isOpen) this.resetModal();
  }

  resetModal(): void {
    this.selectedTrainer = '';
    this.selectedDate = '';
    this.selectedTime = '';
    this.availableSlots = [...this.allSlots];
    this.clearErrors();
  }

  onTrainerChange(value: string): void {
    this.selectedTrainer = value;
    this.selectedDate = '';
    this.selectedTime = '';
    this.availableSlots = [...this.allSlots];
    this.clearErrors();
  }

  onDateChange(value: string): void {
    this.clearErrors();

    if (!this.selectedTrainer) {
      this.trainerError = 'Please select a trainer first.';
      this.selectedDate = '';
      return;
    }

    if (!value) {
      this.availableSlots = [...this.allSlots];
      return;
    }

    // Validate Sunday
    const day = new Date(value + 'T00:00:00').getDay();
    if (day === 0) {
      this.dateError = 'Sundays are not available. Please choose another day.';
      this.selectedDate = '';
      return;
    }

    this.selectedDate = value;
    this.selectedTime = '';
    this.loadAvailableSlots();
  }

  onTimeChange(): void {
    this.timeError = '';
  }

  confirmReservation(): void {
    this.clearErrors();

    if (!this.validateReservation()) {
      return;
    }

    this.reservationService.createReservation({
      trainerName: this.selectedTrainer,
      date: this.selectedDate,
      startTime: this.selectedTime
    }).subscribe({
      next: () => {
        this.toast.success('Reserved successfully', 3500);
        this.closeModal();
        this.resetModal();
        this.loadAvailableSlots();
      },
      error: (err) => {
        if (err?.status === 409) {
          this.timeError = 'This time slot is already reserved. Please choose another.';
          this.toast.warning(this.timeError, 4000);
          this.loadAvailableSlots();
        } else {
          this.timeError = 'Reservation failed. Please try again.';
          this.toast.error(this.timeError, 4000);
        }
      }
    });
  }

  private loadAvailableSlots(): void {
    if (!this.selectedTrainer || !this.selectedDate) {
      this.availableSlots = [...this.allSlots];
      return;
    }

    this.reservationService.getReservedSlots(this.selectedTrainer, this.selectedDate)
      .subscribe({
        next: (reservedTimes) => {
          const reservedSet = new Set(reservedTimes.map(t => t.slice(0, 5)));
          this.availableSlots = this.allSlots.filter(s => !reservedSet.has(s.value));

          if (this.availableSlots.length === 0) {
            this.dateError = 'No time slots available for this date. Please choose another date.';
            this.selectedDate = '';
          }
        },
        error: () => {
          this.dateError = 'Failed to load available slots.';
          this.availableSlots = [...this.allSlots];
        }
      });
  }

  private validateReservation(): boolean {
    if (!this.selectedTrainer) {
      this.trainerError = 'Please select a trainer.';
      return false;
    }

    if (!this.selectedDate) {
      this.dateError = 'Please choose a valid date.';
      return false;
    }

    if (!this.selectedTime) {
      this.timeError = 'Please choose a time slot.';
      return false;
    }

    return true;
  }

  private clearErrors(): void {
    this.trainerError = '';
    this.dateError = '';
    this.timeError = '';
  }

  private closeModal(): void {
    const modalToggle = document.getElementById('reserve-modal') as HTMLInputElement | null;
    if (modalToggle) modalToggle.checked = false;
  }

  private buildHourlySlots(fromHour: number, toHour: number): Slot[] {
    const slots: Slot[] = [];
    for (let h = fromHour; h <= toHour; h++) {
      const start = `${String(h).padStart(2, '0')}:00`;
      const end = `${String(h + 1).padStart(2, '0')}:00`;
      slots.push({ value: start, label: `${start} – ${end}` });
    }
    return slots;
  }
}