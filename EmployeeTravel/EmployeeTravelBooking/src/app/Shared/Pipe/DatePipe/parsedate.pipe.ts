import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'parsedate'
})
export class ParsedatePipe implements PipeTransform {

  transform(value: Date | string): string  {
    const date = new Date(value);

    let parsed_date = date.toLocaleDateString ('en-US',{
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    })
    return parsed_date;
  }

}
