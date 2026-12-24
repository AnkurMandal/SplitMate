import { Component, Input, OnInit, inject, numberAttribute, signal } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { GroupService } from '../../core/group.service';
import { GroupDetails } from '../../core/models';
import { BalancesTabComponent } from './balances-tab.component';
import { ExpensesTabComponent } from './expenses-tab.component';
import { MembersTabComponent } from './members-tab.component';
import { PaymentsTabComponent } from './payments-tab.component';
import { SummaryTabComponent } from './summary-tab.component';

@Component({
  selector: 'app-group',
  standalone: true,
  imports: [
    RouterLink,
    MatTabsModule,
    ExpensesTabComponent,
    BalancesTabComponent,
    PaymentsTabComponent,
    SummaryTabComponent,
    MembersTabComponent
  ],
  templateUrl: './group.component.html'
})
export class GroupComponent implements OnInit {
  private groupService = inject(GroupService);

  // The router fills this from the address /groups/:groupId.
  @Input({ required: true, transform: numberAttribute }) groupId!: number;

  group = signal<GroupDetails | null>(null);
  loading = signal(true);

  ngOnInit() {
    this.load();
  }

  load() {
    this.groupService
      .get(this.groupId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe(group => this.group.set(group));
  }
}
