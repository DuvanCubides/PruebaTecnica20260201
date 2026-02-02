import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { HomeService, StudentsParams, StudentsVm } from '../../services/home.service';
import { CommonModule } from '@angular/common';
import { GeneralResponseData } from '../../Types/GeneralResponseData';
import { Pagination } from '../../Common/Ui/pagination/pagination';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-home',
  imports: [CommonModule, Pagination],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  private studentService = inject(HomeService);
  private auth = inject(Auth);
  private cdr = inject(ChangeDetectorRef);

  students: StudentsVm[] = [];

  params: StudentsParams = {
    userId: this.auth.getUser().userId,
    pageIndex: 1,
    pageSize: 5,
    pagination: true,
  };

  totalPages = 0;

  ngOnInit() {
    this.getAll();
  }

  getAll() {
    this.studentService
      .getStudents(this.params)
      .subscribe((res: GeneralResponseData<StudentsVm>) => {
        this.students = [...res.data.data];
        this.totalPages = res.data.pageCount;
        this.cdr.detectChanges();
      });
  }

  changePage(page: number) {
    this.params.pageIndex = page;
    this.getAll();
  }
}
