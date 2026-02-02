import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Modal } from '../../Common/Ui/modal/modal';
import { Classe, ClasseEdit, ClasseVm, ClassService } from '../../services/class.service';
import { TeacherService, TeacherVm } from '../../services/teacher.service';
import { SubjectService, SubjectVm } from '../../services/subject.service';
import { GeneralResponseData } from '../../Types/GeneralResponseData';
import { Pagination } from '../../Common/Ui/pagination/pagination';
import { GeneralParams } from '../../Types/GeneralParams';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-class',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Modal, Pagination],
  templateUrl: './class.html',
  styleUrl: './class.css',
})
export class Class implements OnInit {
  private fb = inject(FormBuilder);
  private classService = inject(ClassService);
  private teacherService = inject(TeacherService);
  private subjectService = inject(SubjectService);
  private cdr = inject(ChangeDetectorRef);

  classes: ClasseVm[] = [];
  teachers: TeacherVm[] = [];
  subjects: SubjectVm[] = [];

  editing: ClasseEdit | null = null;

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
    teacherId: [null as number | null, Validators.required],
    subjectId: [null as number | null, Validators.required],
  });

  ngOnInit() {
    this.getAll();
    this.getTeachers();
    this.getSubjects();
  }

  getAll() {
    this.classService.getClasses(this.params).subscribe((res: GeneralResponseData<ClasseVm>) => {
      this.classes = [...res.data.data];
      this.totalPages = res.data.pageCount;
      this.cdr.detectChanges();
    });
  }

  changePage(page: number) {
    this.params.pageIndex = page;
    this.getAll();
  }

  getTeachers() {
    this.teacherService
      .getTeachers({ pagination: false, pageSize: 1, pageIndex: 1, isActive: true })
      .subscribe((res: GeneralResponseData<TeacherVm>) => {
        this.teachers = [...res.data.data];
        this.cdr.detectChanges();
      });
  }

  getSubjects() {
    this.subjectService
      .getSubjects({ pagination: false, pageSize: 1, pageIndex: 1, isActive: true })
      .subscribe((res: GeneralResponseData<SubjectVm>) => {
        this.subjects = [...res.data.data];
        this.cdr.detectChanges();
      });
  }

  openCreate() {
    this.editing = null;
    this.form.reset();
    this.showFormModal = true;
  }

  openEdit(c: ClasseEdit) {
    this.editing = c;
    this.form.patchValue({
      teacherId: c.teacherId,
      subjectId: c.subjectId,
    });
    this.showFormModal = true;
  }

  submit() {
    if (this.form.invalid) return;

    const value = this.form.value as Classe;

    if (this.editing) {
      this.classService.updateClass({ ...value, id: this.editing.id }).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showFormModal = false;
        this.cdr.detectChanges();
      });
    } else {
      this.classService.createClass(value).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');

        this.getAll();
        this.showFormModal = false;
        this.cdr.detectChanges();
      });
    }
  }

  openDelete(id: number) {
    this.deletingId = id;
    this.showDeleteModal = true;
  }

  confirmDelete() {
    if (!this.deletingId) return;

    this.classService.deleteClass(this.deletingId).subscribe((res) => {
      if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
      else Swal.fire('Respuesta', res.message, 'error');
      this.getAll();
      this.showDeleteModal = false;
      this.cdr.detectChanges();
    });
  }
}
