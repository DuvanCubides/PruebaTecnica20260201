import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Modal } from '../../Common/Ui/modal/modal';
import { ClassroomParams, ClassroomService, ClassroomVm } from '../../services/classroom.service';
import { ClasseVm, ClassService } from '../../services/class.service';
import { Auth } from '../../services/auth';
import { GeneralResponseData } from '../../Types/GeneralResponseData';
import { Pagination } from '../../Common/Ui/pagination/pagination';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-classroom',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Modal, Pagination],
  templateUrl: './classroom.html',
  styleUrl: './classroom.css',
})
export class Classroom implements OnInit {
  private fb = inject(FormBuilder);
  private classroomService = inject(ClassroomService);
  private classService = inject(ClassService);
  private authService = inject(Auth);
  private cdr = inject(ChangeDetectorRef);

  allocations: ClassroomVm[] = [];
  classes: ClasseVm[] = [];

  showModal = false;
  editingId: number | null = null;
  deletingId: number | null = null;
  showDeleteModal = false;

  params: ClassroomParams = {
    pageIndex: 1,
    pageSize: 5,
    pagination: true,
    isActive: true,
    userId: this.authService.getUser().userId,
  };

  totalPages = 0;

  form = this.fb.group({
    classId: ['', Validators.required],
  });

  ngOnInit() {
    this.getAll();
    this.loadClasses();
  }

  getAll() {
    this.classroomService
      .getClassrooms(this.params)
      .subscribe((res: GeneralResponseData<ClassroomVm>) => {
        this.allocations = [...res.data.data];
        this.totalPages = res.data.pageCount;
        this.cdr.detectChanges();
      });
  }

  changePage(page: number) {
    this.params.pageIndex = page;
    this.getAll();
  }

  loadClasses() {
    this.classService
      .getClasses({ pagination: false, pageSize: 1, pageIndex: 1, isActive: true })
      .subscribe((res: GeneralResponseData<ClasseVm>) => {
        this.classes = [...res.data.data];
        this.cdr.detectChanges();
      });
  }

  open() {
    this.editingId = null;
    this.form.reset();
    this.showModal = true;
  }

  openDelete(id: number) {
    this.deletingId = id;
    this.showDeleteModal = true;
  }

  delete() {
    if (this.deletingId) {
      this.classroomService.deleteClassroom(this.deletingId).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showDeleteModal = false;
      });
      this.cdr.detectChanges();
    }
  }

  submit() {
    if (this.form.invalid) return;

    const nav = this.form.value;
    const payload = {
      studentId: this.authService.getUser().userId,
      classId: Number(nav.classId),
    };

    if (this.editingId) {
      this.classroomService.updateClassroom({ ...payload, id: this.editingId }).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showModal = false;
      });
    } else {
      this.classroomService.createClassroom(payload).subscribe((res) => {
        if (res.code === 1) Swal.fire('Respuesta', res.message, 'success');
        else Swal.fire('Respuesta', res.message, 'error');
        this.getAll();
        this.showModal = false;
      });
    }
    this.cdr.detectChanges();
  }
}
