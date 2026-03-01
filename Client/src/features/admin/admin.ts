import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService, UserWithRoles } from '../../core/services/admin.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-admin',
  imports: [CommonModule, FormsModule],
  templateUrl: './admin.html',
  styleUrl: './admin.css',
})
export class Admin implements OnInit {
  private adminService = inject(AdminService);
  private toast = inject(ToastService);

  protected users = signal<UserWithRoles[]>([]);
  protected loading = signal<boolean>(true);
  protected selectedUser = signal<UserWithRoles | null>(null);
  protected editingRoles = signal<{ [key: string]: boolean }>({});
  protected saving = signal<boolean>(false);

  protected availableRoles = ['Admin', 'Moderator', 'Member'];

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading.set(true);
    this.adminService.getUsersWithRoles().subscribe({
      next: (users) => {
        this.users.set(users);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load users:', err);
        this.toast.error('Failed to load users');
        this.loading.set(false);
      }
    });
  }

  openEditRoles(user: UserWithRoles): void {
    this.selectedUser.set(user);

    const rolesMap: { [key: string]: boolean } = {};
    this.availableRoles.forEach(role => {
      rolesMap[role] = user.roles.includes(role);
    });
    this.editingRoles.set(rolesMap);

    const modal = document.getElementById('edit_roles_modal') as HTMLDialogElement;
    modal?.showModal();
  }

  closeModal(): void {
    const modal = document.getElementById('edit_roles_modal') as HTMLDialogElement;
    modal?.close();
    this.selectedUser.set(null);
    this.editingRoles.set({});
    this.saving.set(false);
  }

  toggleRole(role: string): void {
    const current = this.editingRoles();
    this.editingRoles.set({
      ...current,
      [role]: !current[role]
    });
  }

  saveRoles(): void {
    const user = this.selectedUser();
    if (!user) return;

    const selectedRoles = this.availableRoles.filter(role => this.editingRoles()[role]);

    if (selectedRoles.length === 0) {
      this.toast.warning('User must have at least one role');
      return;
    }

    this.saving.set(true);

    this.adminService.editRoles(user.id, selectedRoles).subscribe({
      next: (updatedRoles) => {
        const users = this.users();
        const index = users.findIndex(u => u.id === user.id);
        if (index !== -1) {
          users[index].roles = updatedRoles;
          this.users.set([...users]);
        }

        this.toast.success('Roles updated successfully');
        this.closeModal();
      },
      error: (err) => {
        console.error('Failed to update roles:', err);
        this.toast.error('Failed to update roles');
        this.saving.set(false);
      }
    });
  }
}