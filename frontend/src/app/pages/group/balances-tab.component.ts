import { CurrencyPipe } from '@angular/common';
import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { finalize } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { ExpenseService } from '../../core/expense.service';
import { Balances, GroupDetails, Payment } from '../../core/models';

@Component({
  selector: 'app-balances-tab',
  standalone: true,
  imports: [CurrencyPipe, MatCardModule, MatButtonModule],
  templateUrl: './balances-tab.component.html'
})
export class BalancesTabComponent implements OnInit {
  private expenseService = inject(ExpenseService);
  private myId = inject(AuthService).user()!.userId;

  @Input({ required: true }) group!: GroupDetails;

  balances = signal<Balances | null>(null);
  saving = signal(false);

  ngOnInit() {
    this.load();
  }

  // The API only lets the payer or the receiver mark a payment as settled.
  isMine(payment: Payment) {
    return payment.fromUserId === this.myId || payment.toUserId === this.myId;
  }

  settle(payment: Payment) {
    // A recorded payment cannot be undone, so ask first.
    if (!confirm(`Mark ₹${payment.amount.toFixed(2)} from ${payment.fromName} to ${payment.toName} as settled?`)) return;

    this.saving.set(true);
    this.expenseService
      .addSettlement(this.group.id, {
        fromUserId: payment.fromUserId,
        toUserId: payment.toUserId,
        amount: payment.amount
      })
      .pipe(finalize(() => {
        // Reload after an error too: the other person may have just settled the same payment.
        this.saving.set(false);
        this.load();
      }))
      .subscribe();
  }

  private load() {
    this.expenseService.getBalances(this.group.id).subscribe(balances => this.balances.set(balances));
  }
}
