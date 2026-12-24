import { ExpenseCategory } from './models';

// How each category is shown on screen.
export const CATEGORIES: Record<ExpenseCategory, { label: string; icon: string }> = {
  Rent: { label: 'Rent', icon: 'home' },
  Electricity: { label: 'Electricity', icon: 'bolt' },
  Water: { label: 'Water', icon: 'water_drop' },
  Groceries: { label: 'Groceries', icon: 'shopping_cart' },
  WiFi: { label: 'Wi-Fi', icon: 'wifi' },
  Other: { label: 'Other', icon: 'category' }
};
