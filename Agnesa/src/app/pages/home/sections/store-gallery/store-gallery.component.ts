import { Component } from '@angular/core';
import { SwiperFullscreenComponent } from '../../components/swiper-fullscreen/swiper-fullscreen.component';

@Component({
  selector: 'app-store-gallery',
  standalone: true,
  imports: [SwiperFullscreenComponent],
  templateUrl: './store-gallery.component.html'
})
export class StoreGalleryComponent {}
