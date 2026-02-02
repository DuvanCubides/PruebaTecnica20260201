import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { Subject, SubjectEdit, SubjectService, SubjectVm } from '../../services/subject.service';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { InputField } from '../../Common/Ui/input-field/input-field';
import { Modal } from '../../Common/Ui/modal/modal';
import { GeneralResponseData } from '../../Types/GeneralResponseData';
import { Pagination } from '../../Common/Ui/pagination/pagination';
import { GeneralParams } from '../../Types/GeneralParams';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-subjects',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, InputField, Modal, Pagination],
  templateUrl: './subjects.html',
  styleUrl: './subjects.css',
})
export class Subjects implements OnInit {
  private fb = inject(FormBuilder);
  private cdr = inject(ChangeDetectorRef);
  private subjectService = inject(SubjectService);

  Subjects: SubjectVm[] = [];
  editing: SubjectEdit | null = null;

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
    credits: [3, [Validators.required, Validators.min(1)]],
  });

  ngOnInit() {
    this.getAll();
  }

  getAll() {
    this.subjectService
      .getSubjects(this.params)
      .subscribe((res: GeneralResponseData<SubjectVm>) => {
        this.Subjects = [...res.data.data];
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
    this.form.reset({ credits: 3 });
    this.showFormModal = true;
  }

  openEdit(m: SubjectEdit) {
    this.editing = m;
    this.form.patchValue(m);
    this.showFormModal = true;
  }

  submit() {
    if (this.form.invalid) return;

    const value = this.form.value as Subject;

    if (this.editing) {
      this.subjectService.updateSubject({ ...value, id: this.editing.id }).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showFormModal = false;
      });
    } else {
      this.subjectService.createSubject(value).subscribe((res) => {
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
      this.subjectService.deleteSubject(this.deletingId).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showDeleteModal = false;
      });
      this.cdr.detectChanges();
    }
  }
}
