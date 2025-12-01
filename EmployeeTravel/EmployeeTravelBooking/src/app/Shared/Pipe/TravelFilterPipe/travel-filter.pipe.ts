import { Pipe, PipeTransform } from '@angular/core';
import { TravelRequest } from 'src/app/Model/TravelRequest';

@Pipe({
  name: 'travelFilter'
})
export class TravelFilterPipe implements PipeTransform {

  transform(value: TravelRequest[] , status : string, travelInFilter : string) : TravelRequest[] {
       
       let result : TravelRequest[]  = [];
       
      if(travelInFilter === 'Domestic' || travelInFilter === 'International'){
      for (let index = 0; index < value.length; index++) {
        if(value[index].status !== status && value[index].travelIn === travelInFilter){
           result.push(value[index]);
        }
      }
      }
      else{
        for (let index = 0; index < value.length; index++) {
          if(value[index].status !== status){
             result.push(value[index]);
          }
        }
      }
      return result;
    
  }

}
