import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'timeAgo',
  standalone: false
})
export class TimeAgoPipe implements PipeTransform {
  transform(value: Date | string | null | undefined): string {
    if (!value) {
      return '';
    }

    const date = value instanceof Date ? value : new Date(value);
    const elapsedSeconds = Math.floor((Date.now() - date.getTime()) / 1000);

    if (Number.isNaN(elapsedSeconds)) {
      return '';
    }

    if (elapsedSeconds < 45) {
      return 'just now';
    }

    const units: Array<[number, string]> = [
      [31536000, 'year'],
      [2592000, 'month'],
      [604800, 'week'],
      [86400, 'day'],
      [3600, 'hour'],
      [60, 'minute']
    ];

    for (const [unitLength, unitName] of units) {
      if (elapsedSeconds >= unitLength) {
        const count = Math.floor(elapsedSeconds / unitLength);
        return `${count} ${unitName}${count === 1 ? '' : 's'} ago`;
      }
    }

    return 'just now';
  }
}
