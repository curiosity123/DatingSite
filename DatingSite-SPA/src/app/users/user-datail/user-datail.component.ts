import { Component, OnInit, ViewChild } from '@angular/core';
import { User } from 'src/app/models/User';
import { UserService } from 'src/app/_services/user.service';
import { AlertifyService } from 'src/app/_services/alertify.service';
import { ActivatedRoute } from '@angular/router';
import { TabsetComponent } from 'ngx-bootstrap/tabs';
import { AuthService } from 'src/app/_services/auth.service';
import { Photo } from 'src/app/models/Photo';

@Component({
  standalone: false,
  selector: 'app-user-datail',
  templateUrl: './user-datail.component.html',
  styleUrls: ['./user-datail.component.css']
})
export class UserDatailComponent implements OnInit {

  @ViewChild('userTabs', { static: true }) userTabs: TabsetComponent;


  user: User;
  selectedPhotoIndex = 0;

  constructor(
    private userService: UserService,
    private alertifyService: AlertifyService,
    private route: ActivatedRoute,
    private authService: AuthService
  ) { }

  ngOnInit() {
    this.route.data.subscribe(data => {
      this.user = data.user;
    });
    this.route.queryParams.subscribe(params => {
      const selectedTab = Number(params.tab) || 0;
      const tabIndex = selectedTab > 0 ? selectedTab : 0;
      if (this.userTabs?.tabs[tabIndex]) {
        this.userTabs.tabs[tabIndex].active = true;
      }
    });
  }

  get selectedPhoto(): Photo | undefined {
    return this.user?.photos?.[this.selectedPhotoIndex];
  }

  selectPhoto(index: number): void {
    if (index >= 0 && index < (this.user?.photos?.length ?? 0)) {
      this.selectedPhotoIndex = index;
    }
  }

  showPreviousPhoto(): void {
    const photoCount = this.user?.photos?.length ?? 0;
    if (photoCount > 0) {
      this.selectedPhotoIndex = (this.selectedPhotoIndex + photoCount - 1) % photoCount;
    }
  }

  showNextPhoto(): void {
    const photoCount = this.user?.photos?.length ?? 0;
    if (photoCount > 0) {
      this.selectedPhotoIndex = (this.selectedPhotoIndex + 1) % photoCount;
    }
  }

  like(id: number) {
    console.log("poszło");
    this.userService.sendLike(this.authService.decodedToken.nameid, id).subscribe(res => {
      this.alertifyService.success('User was liked :)');
    }, error => {
      this.alertifyService.error('something went wrong :( ');
    });
  }

  selectTab(tabId: number) {
    this.userTabs.tabs[tabId].active = true;
  }

}
