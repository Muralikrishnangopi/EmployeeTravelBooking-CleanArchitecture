import { Component, HostListener } from '@angular/core';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent {
  isNavbarVisible = false;
 
  
  toggleNavbar() {
    this.isNavbarVisible = !this.isNavbarVisible;
  }
 
  @HostListener('document:click', ['$event'])
  closeNavbar(event: Event) {
    const target = event.target as HTMLElement;
    // Close the navbar if clicking outside of it and not on the hamburger
    if (!target.closest('.navbar') && !target.closest('.hamburger')) {
      this.isNavbarVisible = false;
    }
}
}
