import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { ChartCardComponent } from '../shared/chartCard/chartCard.component';
import { JobsComponent } from '../jobs/jobs.component';

interface JobAnalysisDto {
  applied: number;
  shortlisted: number;
  writtenRound: number;
  interview: number;
  hrRound: number;
  selected: number;
}

interface DropoutAnalysisDto {
  applied: number;
  shortlisted: number;
  writtenRound: number;
  interview: number;
  hrRound: number;
  selected: number;
}

interface OutcomeDistributionDto {
  selectedPercentage: number;
  dropoutPercentage: number;
}

interface JobOverviewDto {
  totalApplications: number;
  selectedApplications: number;
  rejectedApplications: number;
  shortlistedApplications: number;
  writtenRoundApplications: number;
  interviewApplications: number;
  hrRoundApplications: number;
}

interface JobDto {
  jobId: number;
  title: string;
  description: string;
  deadline: string;
  state: number;
}

@Component({
  selector: 'app-job-details',
  standalone: true,
  imports: [CommonModule, ChartCardComponent],
  templateUrl: './jobDetails.component.html',
  styleUrls: ['./jobDetails.component.css']
})
export class JobDetailsComponent implements OnInit {

/*overview*/

overviewData = {
  totalApplications: 0,
  selectedApplications: 0,
  rejectedApplications: 0,
  shortlistedApplications: 0,
  writtenRoundApplications: 0,
  interviewApplications: 0,
  hrRoundApplications: 0
};








  /* charts*/
  jobId = 0;
  loading = true;
  error = '';

  funnelLabels = ['Applied', 'Shortlisted', 'Written Round', 'Interview', 'HR Round', 'Selected'];
  funnelData = [0, 0, 0, 0, 0, 0];



  funnelColors = ['#1e3a8a', '#2563eb', '#3b82f6', '#60a5fa', '#93c5fd', '#dbeafe'];
  funnelOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: true,
        position: 'top' as any
      }
    }
  };

  dropoutLabels = ['Applied to Shortlisted', 'Shortlisted to Written', 'Written to Interview', 'Interview to HR', 'HR to Selected'];
  dropoutData = [0, 0, 0, 0, 0];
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

  outcomeLabels = ['Selected', 'Dropout'];
  outcomeData = [0, 0];
  outcomeColors = ['#22c55e', '#ef4444'];
  outcomeOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: true,
        position: 'right' as any
      },
      tooltip: {
        callbacks: {
          label: (context: any) => {
            const total = context.dataset.data.reduce((a: number, b: number) => a + b, 0);
            const percentage = total ? ((context.raw / total) * 100).toFixed(2) : '0.00';
            return `${context.label}: ${context.raw} (${percentage}%)`;
          }
        }
      }
    }
  };

  private readonly apiBase = 'http://localhost:5000/api/job';

  constructor(private route: ActivatedRoute, private http: HttpClient) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.error = 'Invalid job identifier';
      this.loading = false;
      return;
    }

    this.jobId = id;
    this.loadJobAnalytics(id);
    this.loadJobTitle(id);
  }

  jobTitle = '';

  private loadJobTitle(id: number) {
    this.http.get<JobDto>(`${this.apiBase}/${id}`)
    .subscribe((job) => {
      this.jobTitle = job.title;
    });
}
  

  private loadJobAnalytics(id: number) {
    forkJoin({
      funnel: this.http.get<JobAnalysisDto>(`${this.apiBase}/${id}/funnelAnalysis`).pipe(
        catchError((error) => {
          console.error('Funnel analysis request failed:', error);
          this.error = 'Failed to load funnel analysis';
          return of<JobAnalysisDto | null>(null);
        })
      ),
      dropout: this.http.get<DropoutAnalysisDto>(`${this.apiBase}/${id}/dropoutAnalysis`).pipe(
        catchError((error) => {
          console.error('Dropout analysis request failed:', error);
          this.error = 'Failed to load dropout analysis';
          return of<DropoutAnalysisDto | null>(null);
        })
      ),
      outcome: this.http.get<OutcomeDistributionDto>(`${this.apiBase}/${id}/outcomeDistribution`).pipe(
        catchError((error) => {
          console.error('Outcome distribution request failed:', error);
          this.error = 'Failed to load outcome distribution';
          return of<OutcomeDistributionDto | null>(null);
        })
      ),
      overview: this.http.get<JobOverviewDto>(`${this.apiBase}/${id}/overview`).pipe(
        catchError((error) => {
          console.error('Overview request failed:', error);
          this.error = 'Failed to load job overview';
          return of<JobOverviewDto | null>(null);
        })
      )
    }).subscribe(({ funnel, dropout, outcome, overview }) => {
      console.log('Overview data received:', overview);
      
      if (overview) {
        this.overviewData = {
          totalApplications: overview.totalApplications,
          selectedApplications: overview.selectedApplications,
          rejectedApplications: overview.rejectedApplications,
          shortlistedApplications: overview.shortlistedApplications,
          writtenRoundApplications: overview.writtenRoundApplications,
          interviewApplications: overview.interviewApplications,
          hrRoundApplications: overview.hrRoundApplications
        };
        console.log('Overview data set:', this.overviewData);
      } else {
        console.log('Overview is null or undefined');
      }

      if (funnel) {
        this.funnelData = [
          funnel.applied,
          funnel.shortlisted,
          funnel.writtenRound,
          funnel.interview,
          funnel.hrRound,
          funnel.selected
        ];
      }

      if (dropout) {
        this.dropoutData = [
          dropout.applied,
          dropout.shortlisted,
          dropout.writtenRound,
          dropout.interview,
          dropout.hrRound
        ];
      }

      if (outcome) {
        this.outcomeData = [outcome.selectedPercentage, outcome.dropoutPercentage];
      }

      this.loading = false;
    });
  }
}
