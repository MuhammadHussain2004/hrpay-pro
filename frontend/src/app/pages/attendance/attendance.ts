import { Component, inject, computed, signal } from '@angular/core';

import { Hr } from '../../core/services/hr.ts';

import { AttendanceStatus } from '../../core/models/employee';

@Component({
  selector: 'app-attendance',
  imports: [],
  templateUrl: './attendance.html',
  styleUrl: './attendance.css'
})
export class Attendance {
  savingAttendance = signal(false);

  hr = inject(Hr);

  statuses: AttendanceStatus[] = [
    'Present',
    'Absent',
    'On Leave',
    'Not Marked'
  ];

  attendanceStats = computed(() => {

    return this.statuses.map(status => ({

      name: status,

      count: this.hr.employees().filter(
        employee => employee.attendance === status
      ).length

    }));

  });

  async updateAttendance(
    id: number,
    select: HTMLSelectElement
  ): Promise<void> {

    if (this.savingAttendance()) {
      return;
    }

    const status = this.statuses.find(
      item => item === select.value
    );

    if (!status) {
      return;
    }

    this.savingAttendance.set(true);

    try {

      await this.hr.markAttendance(id, status);

    } catch (error) {

      console.error(error);

      select.value = this.hr.employees()
        .find(employee => employee.id === id)
        ?.attendance ?? 'Not Marked';

      alert('Unable to update attendance.');

    } finally {

      this.savingAttendance.set(false);

    }
  }

  // updateAttendance(id: number, value: string): void {

  //   const status = this.statuses.find(
  //     item => item === value
  //   );

  //   if (status !== undefined) {

  //     this.hr.markAttendance(id, status);

  //   }

  // }

}
