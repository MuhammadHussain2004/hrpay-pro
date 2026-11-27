import {
  Component,
  inject,
  signal,
  computed
} from '@angular/core';

import { DecimalPipe } from '@angular/common';

import { RouterLink } from '@angular/router';

import { DashboardApi } from '../../core/services/dashboard-api';

import { DashboardReport } from '../../core/models/dashboard';

@Component({
  selector: 'app-dashboard',
  imports: [DecimalPipe, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard {

  private dashboardApi = inject(DashboardApi);

  private report = signal<DashboardReport | null>(null);

  loading = signal(false);

  loadError = signal('');

  totalEmployees = computed(() =>
    this.report()?.totalEmployees ?? 0
  );

  totalPayroll = computed(() =>
    this.report()?.totalPayroll ?? 0
  );

  present = computed(() =>
    this.report()?.present ?? 0
  );

  absent = computed(() =>
    this.report()?.absent ?? 0
  );

  onLeave = computed(() =>
    this.report()?.onLeave ?? 0
  );

  notMarked = computed(() =>
    this.report()?.notMarked ?? 0
  );

  attendanceRate = computed(() =>
    this.report()?.attendanceRate ?? 0
  );

  departments = computed(() =>
    this.report()?.departments ?? []
  );

  recentEmployees = computed(() =>
    this.report()?.recentEmployees ?? []
  );

  attendanceChart = computed(() => {

    const total = this.totalEmployees();

    if (total === 0) {
      return '#e2e8f0';
    }

    const p = this.present() / total * 100;

    const a = p + this.absent() / total * 100;

    const l = a + this.onLeave() / total * 100;

    return `conic-gradient(
            #168b65 0% ${p}%,
            #dc2626 ${p}% ${a}%,
            #f59e0b ${a}% ${l}%,
            #94a3b8 ${l}% 100%
        )`;

  });

  constructor() {

    void this.loadDashboard();

  }

  async loadDashboard(): Promise<void> {

    if (this.loading()) return;

    this.loading.set(true);

    this.loadError.set('');

    try {

      const data = await this.dashboardApi.getDashboard();

      this.report.set(data);

    } catch (error) {

      console.error(error);

      this.report.set(null);

      this.loadError.set('Unable to load dashboard.');

    } finally {

      this.loading.set(false);

    }
  }
}
