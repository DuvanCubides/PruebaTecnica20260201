import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { Teacher, TeacherEdit, TeacherService, TeacherVm } from '../../services/teacher.service';
import { InputField } from '../../Common/Ui/input-field/input-field';
import { Modal } from '../../Common/Ui/modal/modal';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { GeneralResponseData } from '../../Types/GeneralResponseData';
import { GeneralParams } from '../../Types/GeneralParams';
import { Pagination } from '../../Common/Ui/pagination/pagination';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-teachers',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, InputField, Modal, Pagination],
  templateUrl: './teachers.html',
  styleUrl: './teachers.css',
})
export class Teachers implements OnInit {
  private fb = inject(FormBuilder);
  private teacherService = inject(TeacherService);
  private cdr = inject(ChangeDetectorRef);

  Teaches: TeacherVm[] = [];
  editing: TeacherEdit | null = null;

  showFormModal = false;
  showDeleteModal = false;
  deletingId: number | null = null;

  params: GeneralParams = {
    pageIndex: 1,
    pageSize: 5,
    pagination: true,
    isActive: true,
  };

  totalPages = 0;

  form = this.fb.group({
    name: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    speciality: ['', Validators.required],
  });

  ngOnInit() {
    this.getAll();
  }

  getAll() {
    this.teacherService
      .getTeachers(this.params)
      .subscribe((res: GeneralResponseData<TeacherVm>) => {
        this.Teaches = [...res.data.data];
        this.totalPages = res.data.pageCount;
        this.cdr.detectChanges();
      });
  }

  changePage(page: number) {
    this.params.pageIndex = page;
    this.getAll();
  }

  openCreate() {
    this.editing = null;
    this.form.reset();
    this.showFormModal = true;
  }

  openEdit(p: TeacherEdit) {
    this.editing = p;
    this.form.patchValue(p);
    this.showFormModal = true;
  }

  submit() {
    if (this.form.invalid) return;

    const value = this.form.value as Teacher;

    if (this.editing) {
      this.teacherService.updateTeacher({ ...value, id: this.editing.id }).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showFormModal = false;
      });
    } else {
      this.teacherService.createTeacher(value).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showFormModal = false;
      });
    }
    this.cdr.detectChanges();
  }

  openDelete(id: number) {
    this.deletingId = id;
    this.showDeleteModal = true;
  }

  confirmDelete() {
    if (this.deletingId) {
      this.teacherService.deleteTeacher(this.deletingId).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showDeleteModal = false;
      });
      this.cdr.detectChanges();
    }
  }
}
