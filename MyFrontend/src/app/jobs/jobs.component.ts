import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './jobs.component.html',
  styleUrls: ['./jobs.component.css']
})
export class JobsComponent {

  searchText = '';
  currentPage = 1;
  itemsPerPage = 4;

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

  //  SEARCH FILTER
  get filteredJobs() {
    return this.jobs.filter(job =>
      job.title.toLowerCase().includes(this.searchText.toLowerCase()) ||
      job.description.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }

  //  PAGINATION
  get paginatedJobs() {
    const start = (this.currentPage - 1) * this.itemsPerPage;
    return this.filteredJobs.slice(start, start + this.itemsPerPage);
  }

  totalPages() {
    return Math.ceil(this.filteredJobs.length / this.itemsPerPage);
  }

  changePage(page: number) {
    this.currentPage = page;
  }

  // reset page when searching
  onSearchChange() {
    this.currentPage = 1;
  }
}