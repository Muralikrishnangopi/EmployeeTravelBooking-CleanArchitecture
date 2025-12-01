import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'employeefilter'
})
export class EmployeeFilter implements PipeTransform {
  transform(items: any[], searchText: string): any[] {
    if (!items) return [];
    if (!searchText) return items;
    searchText = searchText.toLowerCase();
    return items.filter(item => 
      item.fullName.toLowerCase().includes(searchText) || 
      item.id.toString().toLowerCase().includes(searchText)
    );
  }
}
