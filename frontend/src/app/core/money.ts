import { Validators } from '@angular/forms';

// JavaScript numbers are not exact for decimals (0.1 + 0.2 is not 0.3), so sums are done in whole paise.
export const toPaise = (amount: number | null) => Math.round((amount ?? 0) * 100);

export const isValidMoney = (amount: number) => amount >= 0 && /^\d+(\.\d{1,2})?$/.test(String(amount));

// The same limits as the API.
export const amountValidators = [
  Validators.required,
  Validators.min(0.01),
  Validators.max(10_000_000),
  Validators.pattern(/^\d+(\.\d{1,2})?$/)
];
