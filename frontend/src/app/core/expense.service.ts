import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Balances, CreateExpense, CreateSettlement, Expense, MonthlySummary, Settlement } from './models';

@Injectable({ providedIn: 'root' })
export class ExpenseService {
  private http = inject(HttpClient);

  getExpenses(groupId: number) {
    return this.http.get<Expense[]>(`/api/groups/${groupId}/expenses`);
  }

  addExpense(groupId: number, expense: CreateExpense) {
    return this.http.post<Expense>(`/api/groups/${groupId}/expenses`, expense);
  }

  getBalances(groupId: number) {
    return this.http.get<Balances>(`/api/groups/${groupId}/balances`);
  }

  getSettlements(groupId: number) {
    return this.http.get<Settlement[]>(`/api/groups/${groupId}/settlements`);
  }

  addSettlement(groupId: number, settlement: CreateSettlement) {
    return this.http.post<Settlement>(`/api/groups/${groupId}/settlements`, settlement);
  }

  getMonthlySummary(groupId: number, year: number, month: number) {
    return this.http.get<MonthlySummary>(`/api/groups/${groupId}/summary`, { params: { year, month } });
  }
}
