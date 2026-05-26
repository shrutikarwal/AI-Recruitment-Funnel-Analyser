import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChartCardComponent } from '../shared/chartCard/chartCard.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, ChartCardComponent],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent {
  

  overviewData = {
    totalJobPosts: 45,
    totalApplications: 1000,
    totalApplicationsPercentage: 18.2,
    selectedApplications: 50,
    selectedApplicationsPercentage: 7.4,
    rejectedApplications: 950,
    rejectedApplicationsPercentage: -3.2
  };

  funnelLabels = ['Applied', 'Shortlisted', 'Written Round', 'Interview', 'HR Round', 'Selected'];
  funnelData = [1000, 600, 400, 250, 120, 50];
  funnelColors = ['#1e3a8a', '#2563eb', '#3b82f6', '#60a5fa', '#93c5fd', '#dbeafe'];
  funnelOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: true,
        position: 'top' as any
      },
      tooltip: {
        callbacks: {
          label: (context: any) => {
            const value = context.raw;
            const label = context.label;
            return `${label}: ${value}`;
          }
        }
      }
    },
    scales: {
      y: {
        beginAtZero: true
      }
    }
  };

  dropoutLabels = ['Applied to Shortlisted', 'Shortlisted to Written', 'Written to Interview', 'Interview to HR', 'HR to Selected'];
  dropoutData = [40, 33.3, 37.5, 52, 58.3];
  dropoutColors = ['#ee0404', '#f97316', '#eab308', '#84cc16', '#22c55e'];
  dropoutOptions = {
    responsive: true,
    maintainAspectRatio: false,
    indexAxis: 'y' as any,
    plugins: {
      legend: {
        display: true,
        position: 'top' as any
      },
      tooltip: {
        callbacks: {
          label: (context: any) => {
            return `Dropout Rate: ${context.raw.toFixed(2)}%`;
          }
        }
      }
    },
    scales: {
      x: {
        beginAtZero: true,
        max: 100,
        ticks: {
          callback: (value: any) => `${value}%`
        }
      }
    }
  };

  outcomeLabels = ['Selected', 'Rejected'];
  outcomeData = [180, 1020];
  outcomeColors = ['#22c55e', '#ef4444'];
  outcomeOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: true,
        position: 'left' as any
      },
      tooltip: {
        callbacks: {
          label: (context: any) => {
            const total = context.dataset.data.reduce((a: number, b: number) => a + b, 0);
            const percentage = ((context.raw / total) * 100).toFixed(2);
            return `${context.label}: ${context.raw} (${percentage}%)`;
          }
        }
      }
    }
  };
}
