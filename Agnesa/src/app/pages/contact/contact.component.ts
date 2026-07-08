import { Component } from '@angular/core';
import { PageBannerComponent } from '../../shared/components/page-banner/page-banner.component';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { ContactFormComponent } from './sections/contact-form/contact-form.component';
import { ContactInfoComponent } from './sections/contact-info/contact-info.component';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [PageBannerComponent, NgxScrollAnimationsDirective, ContactFormComponent, ContactInfoComponent],
  templateUrl: './contact.component.html'
})
export class ContactComponent {}
