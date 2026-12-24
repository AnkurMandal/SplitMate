import { Component, EventEmitter, Input, Output, inject, signal } from '@angular/core';
import { FormGroupDirective, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';
import { GroupService } from '../../core/group.service';
import { GroupDetails } from '../../core/models';

@Component({
  selector: 'app-members-tab',
  standalone: true,
  imports: [ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  templateUrl: './members-tab.component.html'
})
export class MembersTabComponent {
  private groupService = inject(GroupService);

  @Input({ required: true }) group!: GroupDetails;
  @Output() invited = new EventEmitter<void>(); // Tells the group page to reload the group.

  saving = signal(false);
  form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]]
  });

  invite(formDirective: FormGroupDirective) {
    if (this.form.invalid) return;

    this.saving.set(true);
    this.groupService
      .invite(this.group.id, this.form.getRawValue().email)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe(() => {
        formDirective.resetForm();
        this.invited.emit();
      });
  }
}
