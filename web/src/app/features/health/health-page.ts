import { Component, OnInit, WritableSignal, inject, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';

import { HealthService } from './health.service';

type HealthStatus = 'checking' | 'healthy' | 'unreachable';

@Component({
  imports: [MatCardModule],
  selector: 'app-health-page',
  styleUrl: './health-page.scss',
  templateUrl: './health-page.html',
})
export class HealthPage implements OnInit {
  protected readonly status: WritableSignal<HealthStatus> = signal<HealthStatus>('checking');

  private readonly healthService: HealthService = inject(HealthService);

  ngOnInit(): void {
    this.healthService.getHealth().subscribe({
      next: (): void => {
        this.status.set('healthy');
      },
      error: (error: unknown): void => {
        console.error('Health check failed', error);
        this.status.set('unreachable');
      },
    });
  }
}
