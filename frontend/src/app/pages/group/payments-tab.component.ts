import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormGroupDirective, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { finalize } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { ExpenseService } from '../../core/expense.service';
import { GroupDetails, Settlement } from '../../core/models';
import { amountValidators } from '../../core/money';

@Component({
  selector: 'app-payments-tab',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatButtonToggleModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  templateUrl: './payments-tab.component.html'
})
export class PaymentsTabComponent implements OnInit {
  private expenseService = inject(ExpenseService);
  private myId = inject(AuthService).user()!.userId;

  @Input({ required: true }) group!: GroupDetails;

  settlements = signal<Settlement[] | null>(null);
  saving = signal(false);

  // The API only lets the payer or the receiver record a payment, so one side is always "me".
  form = inject(FormBuilder).group({
    direction: ['paid' as 'paid' | 'received', Validators.required],
    otherUserId: [null as number | null, Validators.required],
    amount: [null as number | null, amountValidators]
  });

  get otherMembers() {
    return this.group.members.filter(m => m.userId !== this.myId);
  }

  ngOnInit() {
    this.load();
  }

  submit(formDirective: FormGroupDirective) {
    if (this.form.invalid) return;

    const { direction, otherUserId, amount } = this.form.getRawValue();
    const iPaid = direction === 'paid';

    this.saving.set(true);
    this.expenseService
      .addSettlement(this.group.id, {
        fromUserId: iPaid ? this.myId : otherUserId!,
        toUserId: iPaid ? otherUserId! : this.myId,
        amount: amount!
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe(() => {
        formDirective.resetForm({ direction }); // Also clears the "submitted" state, so no errors show.
        this.load();
      });
  }

  private load() {
    this.expenseService.getSettlements(this.group.id).subscribe(settlements => this.settlements.set(settlements));
  }
}
