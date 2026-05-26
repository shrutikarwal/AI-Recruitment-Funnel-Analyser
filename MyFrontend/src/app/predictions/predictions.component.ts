import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from "@angular/router";


@Component({
  selector: 'app-predictions',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './predictions.component.html',
  styleUrls: ['./predictions.component.css']
})
export class PredictionsComponent implements OnInit {
    jobs = [
    { id: 1, title: 'Frontend Developer', description: 'Build UI using Angular', status: 'active' },
    { id: 2, title: 'Backend Developer', description: 'Create APIs and DB logic', status: 'closed' },
    { id: 3, title: 'AI Engineer', description: 'Work on ML models', status: 'active' },
    { id: 4, title: 'DevOps Engineer', description: 'CI/CD pipelines & deployment', status: 'closed' },
    { id: 5, title: 'Full Stack Developer', description: 'Frontend + Backend development', status: 'active' },
    { id: 6, title: 'Data Analyst', description: 'Analyze business data', status: 'active' },
    { id: 7, title: 'System Engineer', description: 'Infrastructure management', status: 'closed' },
    { id: 8, title: 'ML Engineer', description: 'Train and deploy ML models', status: 'active' }
  ];

    searchText = '';
    currentPage = 1;
    itemsPerPage = 4;

    filteredJobs = this.jobs;
    paginatedActiveJobs : any[] = [];

    ngOnInit(): void {
      this.filterActiveJobs();
    }

    filterActiveJobs() {
      const activeJobs = this.filteredJobs.filter(job => job.status === 'active');
      const startIndex = (this.currentPage - 1) * this.itemsPerPage;
      const endIndex = startIndex + this.itemsPerPage;

      this.paginatedActiveJobs = activeJobs.slice(startIndex, endIndex);
    }

    onSearchChange() {
      this.filteredJobs = this.jobs.filter(job => job.title.toLowerCase().includes(this.searchText.toLowerCase()) );

      this.currentPage = 1;
      this.filterActiveJobs();
    }

    changePage(Page: number) {
      this.currentPage = Page;
      this.filterActiveJobs();
    }

    totalPages(): number {

      const activeJobs = this.filteredJobs.filter(job => job.status === 'active');
      return Math.ceil(activeJobs.length / this.itemsPerPage);
    }

}   
