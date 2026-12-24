import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { GroupDetails, GroupSummary, Invitation } from './models';

@Injectable({ providedIn: 'root' })
export class GroupService {
  private http = inject(HttpClient);

  getMine() {
    return this.http.get<GroupSummary[]>('/api/groups');
  }

  get(groupId: number) {
    return this.http.get<GroupDetails>(`/api/groups/${groupId}`);
  }

  create(name: string) {
    return this.http.post<GroupDetails>('/api/groups', { name });
  }

  invite(groupId: number, email: string) {
    return this.http.post<Invitation>(`/api/groups/${groupId}/invitations`, { email });
  }

  getMyInvitations() {
    return this.http.get<Invitation[]>('/api/invitations');
  }

  answerInvitation(invitationId: number, answer: 'accept' | 'decline') {
    return this.http.post<void>(`/api/invitations/${invitationId}/${answer}`, null);
  }
}
