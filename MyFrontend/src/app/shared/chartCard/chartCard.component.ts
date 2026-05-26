import {
  Component,
  Input,
  AfterViewInit,
  ElementRef,
  ViewChild,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { Chart } from 'chart.js/auto';

@Component({
  selector: 'app-chart-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './chartCard.component.html',
  styleUrls: ['./chartCard.component.css']
})
export class ChartCardComponent implements AfterViewInit, OnChanges {

  @Input() title: string = '';

  @Input() chartType: any = 'bar';

  @Input() labels: string[] = [];

  @Input() datasetLabel: string = '';

  @Input() data: number[] = [];

  @Input() datasets: any[] = [];

  @Input() backgroundColor: any = '#3b82f6';



  @Input() options: any = {
    responsive: true,
    maintainAspectRatio: false
  };

  @ViewChild('chartCanvas')
  chartCanvas!: ElementRef<HTMLCanvasElement>;

  chart: any;

  ngAfterViewInit(): void {
    this.createChart();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (!this.chartCanvas || !this.chartCanvas.nativeElement) {
      return;
    }

    if (this.chart) {
      this.chart.destroy();
    }

    this.createChart();
  }

  createChart() {
    if (!this.chartCanvas || !this.chartCanvas.nativeElement) {
      return;
    }

    const chartData = {
      labels: this.labels,
      datasets: this.datasets.length
        ? this.datasets
        : [
            {
              label: this.datasetLabel,
              data: this.data,
              backgroundColor: this.backgroundColor
            }
          ]
    };

    this.chart = new Chart(this.chartCanvas.nativeElement, {
      type: this.chartType,
      data: chartData,
      options: this.options
    });
  }
}