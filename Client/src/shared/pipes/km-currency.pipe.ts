import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'kmCurrency',
  standalone: true
})
export class KmCurrencyPipe implements PipeTransform {
  transform(value: number | null | undefined): string {
    if (value == null) return '-';
    return new Intl.NumberFormat('bs-BA', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }).format(value) + ' KM';
  }
}
