import { CurrencyPipe, formatDate } from '@angular/common';
import { Component, Input, OnInit, inject, numberAttribute, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { CATEGORIES } from '../../core/categories';
import { ExpenseService } from '../../core/expense.service';
import { GroupService } from '../../core/group.service';
import { ExpenseCategory, GroupDetails, SplitType } from '../../core/models';
import { amountValidators, isValidMoney, toPaise } from '../../core/money';

@Component({
  selector: 'app-add-expense',
  standalone: true,
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatButtonToggleModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  templateUrl: './add-expense.component.html',
  styleUrl: './add-expense.component.scss'
})
export class AddExpenseComponent implements OnInit {
  private expenseService = inject(ExpenseService);
  private groupService = inject(GroupService);
  private router = inject(Router);
  private myId = inject(AuthService).user()!.userId;
  private fb = inject(FormBuilder).nonNullable;

  @Input({ required: true, transform: numberAttribute }) groupId!: number;

  categories = Object.entries(CATEGORIES).map(([value, { label }]) => ({ value, label }));
  group = signal<GroupDetails | null>(null);
  saving = signal(false);

  form = this.fb.group({
    title: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    amount: [null as number | null, amountValidators],
    paidByUserId: [this.myId],
    date: [formatDate(new Date(), 'yyyy-MM-dd', 'en-IN'), Validators.required],
    category: [null as ExpenseCategory | null, Validators.required],
    splitType: ['Equal' as SplitType],
    splits: this.fb.array([] as ReturnType<typeof this.createSplit>[])
  });

  ngOnInit() {
    this.groupService.get(this.groupId).subscribe(group => {
      group.members.forEach(member => this.form.controls.splits.push(this.createSplit(member.userId, member.name)));
      this.group.set(group);
    });
  }

  get isCustom() {
    return this.form.controls.splitType.value === 'Custom';
  }

  get chosenSplits() {
    return this.form.controls.splits.getRawValue().filter(split => split.included);
  }

  // For custom amounts: what is still to be given out. Negative means too much was given out.
  get amountLeft() {
    const givenOut = this.chosenSplits.reduce((sum, split) => sum + toPaise(split.amount), 0);
    return (toPaise(this.form.controls.amount.value) - givenOut) / 100;
  }

  get splitError(): string | null {
    if (this.chosenSplits.length === 0) return 'Choose at least one person.';
    if (!this.isCustom) return null;
    if (this.chosenSplits.some(split => !isValidMoney(split.amount ?? 0))) return 'Use amounts with at most 2 decimals.';
    if (this.amountLeft !== 0) return 'The amounts must add up to the total.';
    return null;
  }

  submit() {
    if (this.form.invalid || this.splitError) return;

    const { splits, ...expense } = this.form.getRawValue();

    this.saving.set(true);
    this.expenseService
      .addExpense(this.groupId, {
        ...expense,
        amount: expense.amount!,
        category: expense.category!,
        splits: this.chosenSplits.map(split => ({
          userId: split.userId,
          amount: this.isCustom ? split.amount ?? 0 : null
        }))
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe(() => this.router.navigate(['/groups', this.groupId]));
  }

  private createSplit(userId: number, name: string) {
    return this.fb.group({ userId, name, included: true, amount: null as number | null });
  }
}
