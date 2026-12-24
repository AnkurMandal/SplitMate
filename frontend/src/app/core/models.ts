// These match the DTOs of the API.

export interface AuthResponse {
  token: string;
  expiresAt: string;
  userId: number;
  name: string;
  email: string;
}

export interface GroupSummary {
  id: number;
  name: string;
  memberCount: number;
}

export interface Member {
  userId: number;
  name: string;
  email: string;
}

export interface GroupDetails {
  id: number;
  name: string;
  members: Member[];
  pendingInvitations: string[];
}

export interface Invitation {
  id: number;
  groupId: number;
  groupName: string;
  invitedBy: string;
  email: string;
}

export type ExpenseCategory = 'Rent' | 'Electricity' | 'Water' | 'Groceries' | 'WiFi' | 'Other';
export type SplitType = 'Equal' | 'Custom';

export interface CreateExpense {
  title: string;
  amount: number;
  paidByUserId: number;
  date: string; // yyyy-MM-dd
  category: ExpenseCategory;
  splitType: SplitType;
  splits: { userId: number; amount: number | null }[];
}

export interface Expense {
  id: number;
  title: string;
  amount: number;
  paidByUserId: number;
  paidByName: string;
  date: string;
  category: ExpenseCategory;
  splitType: SplitType;
  splits: { userId: number; name: string; amount: number }[];
}

export interface CreateSettlement {
  fromUserId: number;
  toUserId: number;
  amount: number;
}

export interface Settlement extends CreateSettlement {
  id: number;
  fromName: string;
  toName: string;
  settledAt: string;
}

export interface Balances {
  members: { userId: number; name: string; balance: number }[]; // Above zero: gets money back.
  payments: Payment[];
}

// A payment that still has to be made.
export interface Payment extends CreateSettlement {
  fromName: string;
  toName: string;
}

export interface MonthlySummary {
  year: number;
  month: number;
  totalSpent: number;
  byCategory: { category: ExpenseCategory; amount: number }[];
  byPerson: { userId: number; name: string; paid: number; share: number }[];
}
