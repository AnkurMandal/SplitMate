import { CurrencyPipe, DatePipe, PercentPipe } from '@angular/common';
import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { Subscription } from 'rxjs';
import { CATEGORIES } from '../../core/categories';
import { ExpenseService } from '../../core/expense.service';
import { GroupDetails, MonthlySummary } from '../../core/models';

@Component({
  selector: 'app-summary-tab',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, PercentPipe, MatCardModule, MatButtonModule, MatIconModule],
  templateUrl: './summary-tab.component.html',
  styleUrl: './summary-tab.component.scss'
})
export class SummaryTabComponent implements OnInit {
  private expenseService = inject(ExpenseService);
  private request?: Subscription;

  @Input({ required: true }) group!: GroupDetails;

  categories = CATEGORIES;
  month = signal(new Date(new Date().getFullYear(), new Date().getMonth(), 1));
  summary = signal<MonthlySummary | null>(null);

  ngOnInit() {
    this.load();
  }

  changeMonth(step: number) {
    // Date handles the year change: month 12 becomes January of the next year.
    this.month.update(month => new Date(month.getFullYear(), month.getMonth() + step, 1));
    this.load();
  }

  // The API sorts categories from highest to lowest, so the first one gets the full-width bar.
  barWidth(amount: number, summary: MonthlySummary) {
    return (amount / summary.byCategory[0].amount) * 100;
  }

  private load() {
    // Cancel the previous request, so a slow old month cannot replace the new one.
    this.request?.unsubscribe();
    this.request = this.expenseService
      .getMonthlySummary(this.group.id, this.month().getFullYear(), this.month().getMonth() + 1)
      .subscribe(summary => this.summary.set(summary));
  }
}
