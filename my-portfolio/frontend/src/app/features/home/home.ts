import { AfterViewInit, Component, ElementRef, inject, viewChild } from '@angular/core';
import { RouterLink } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';
import { PLATFORM_ID } from '@angular/core';
import { NgParticlesService, NgxParticlesModule } from '@tsparticles/angular';
import { loadSlim } from '@tsparticles/slim';
import type { ISourceOptions } from '@tsparticles/engine';
import { gsap } from 'gsap';

@Component({
  imports: [RouterLink, NgxParticlesModule],
  selector: 'app-home',
  styleUrl: './home.scss',
  templateUrl: './home.html',
})
export class Home implements AfterViewInit {
  private readonly platformId = inject(PLATFORM_ID);
  private readonly particlesService = inject(NgParticlesService);
  private readonly heroRef = viewChild<ElementRef<HTMLElement>>('hero');

  protected readonly particlesOptions: ISourceOptions = {
    fullScreen: { enable: false },
    background: { color: { value: 'transparent' } },
    fpsLimit: 60,
    particles: {
      number: { value: 60, density: { enable: true, width: 1200, height: 800 } },
      color: { value: ['#6366f1', '#818cf8', '#a5b4fc'] },
      links: { enable: true, color: '#6366f1', opacity: 0.25, distance: 140 },
      move: { enable: true, speed: 0.6, outModes: { default: 'out' } },
      opacity: { value: 0.5 },
      size: { value: { min: 1, max: 3 } },
    },
    interactivity: {
      events: { onHover: { enable: true, mode: 'grab' } },
      modes: { grab: { distance: 150, links: { opacity: 0.4 } } },
    },
    detectRetina: true,
  };

  constructor() {
    void this.particlesService.init(async (engine) => {
      await loadSlim(engine);
    });
  }

  ngAfterViewInit(): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    const hero = this.heroRef()?.nativeElement;
    if (!hero) {
      return;
    }

    gsap.fromTo(
      hero.querySelectorAll('[data-animate]'),
      { opacity: 0, y: 24 },
      { opacity: 1, y: 0, duration: 0.8, ease: 'power2.out', stagger: 0.15 },
    );
  }
}
