import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';
import { CATEGORIES } from '../../core/categories';
import { ExpenseService } from '../../core/expense.service';
import { Expense, GroupDetails } from '../../core/models';

@Component({
  selector: 'app-expenses-tab',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink, MatButtonModule, MatExpansionModule, MatIconModule],
  templateUrl: './expenses-tab.component.html',
  styleUrl: './expenses-tab.component.scss'
})
export class ExpensesTabComponent implements OnInit {
  private expenseService = inject(ExpenseService);

  @Input({ required: true }) group!: GroupDetails;

  categories = CATEGORIES;
  expenses = signal<Expense[] | null>(null);

  ngOnInit() {
    this.expenseService.getExpenses(this.group.id).subscribe(expenses => this.expenses.set(expenses));
  }
}
