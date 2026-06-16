import { Pipe, PipeTransform } from '@angular/core';
import { Solicitor } from '../models/solicitor.model';

@Pipe({ name: 'locationFilter', pure: false })
export class LocationFilterPipe implements PipeTransform {
  transform(solicitors: Solicitor[], location: string): Solicitor[] {
    return solicitors.filter(s => s.location === location);
  }
}
