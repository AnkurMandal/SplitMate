import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { GroupService } from '../../core/group.service';
import { GroupSummary, Invitation } from '../../core/models';

@Component({
  selector: 'app-groups',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './groups.component.html'
})
export class GroupsComponent implements OnInit {
  private groupService = inject(GroupService);
  private router = inject(Router);

  groups = signal<GroupSummary[] | null>(null); // null = still loading
  invitations = signal<Invitation[]>([]);
  saving = signal(false);
  form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)]]
  });

  ngOnInit() {
    this.load();
  }

  create() {
    if (this.form.invalid) return;

    this.saving.set(true);
    this.groupService
      .create(this.form.getRawValue().name)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe(group => this.router.navigate(['/groups', group.id]));
  }

  answer(invitation: Invitation, answer: 'accept' | 'decline') {
    this.saving.set(true);
    this.groupService
      .answerInvitation(invitation.id, answer)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe(() => this.load());
  }

  private load() {
    this.groupService.getMine().subscribe(groups => this.groups.set(groups));
    this.groupService.getMyInvitations().subscribe(invitations => this.invitations.set(invitations));
  }
}
