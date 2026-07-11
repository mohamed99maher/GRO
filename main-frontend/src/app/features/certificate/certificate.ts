import { Component, computed, ElementRef, inject, input, OnInit, signal, ViewChild } from '@angular/core';
import { CertificateService } from '../../core/services/certificate.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CertificateResponseDto } from '../../core/models/certificate';
import { LoadingService } from '../../core/services/loading.service';
import { CommonModule } from '@angular/common';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-certificate',
  imports: [CommonModule],
  templateUrl: './certificate.html',
  styleUrl: './certificate.css',
})

export class Certificate implements OnInit {
  studentName = input('Noha Abdelmeged');
  roadmapName = input('UI/UX Design Roadmap');
  issuedDate = input('12 June 2026');
  certificateType = input('Certificate of Achievement');
  completionLine = input('Successfully Completed The Gro Learning Roadmap');
  recipientLabel = input('Proudly Presented To');
certificateData = signal<CertificateResponseDto | null>(null);
readonly fullName = computed(() => {
  const d = this.certificateData();
  return d ? `${d.firstName} ${d.lastName}` : '';
});
errorMessage = signal<string>('');
constructor(
  private certService: CertificateService, 
    private router: Router,
    private route: ActivatedRoute,
  ) {}
  @ViewChild('certificateZone', { static: false }) certificateZone!: ElementRef;  
  loadingService = inject(LoadingService);
  public toastr = inject(ToastrService);
    showloader=signal<boolean> (false);
    
 isLoadingState() {
  this.loadingService.isloading.subscribe((value) => {
    this.showloader.set(value);
  });
}
//in course details component
 /* onGenerateCertificate(courseId: number) {
    this.certService.generateCertificate(courseId).subscribe({
      next: (response) => {
        if (response.success) {
          const certCode = response.data.certificateCode;
          console.log('Certificate generated successfully:', certCode);
          this.router.navigate(['/certificate', certCode]);
        } else {
          alert(response.message);
        }
      },
      error: (err) => console.error(err)
    });
  }
*/

//in roadmap after submit
onGenerateCertificate(courseId: number) {
    this.certService.generateCertificateRoadmap(courseId).subscribe({
      next: (response) => {
        if (response.success) {
          const certCode = response.data.certificateCode;
          console.log('Certificate generated successfully:', certCode);
          this.router.navigate(['/certificate', certCode]);
        } else {
          alert(response.message);
        }
      },
      error: (err) => console.error(err)
    });
  }
ngOnInit(): void {
  this.isLoadingState();
//Certifcate course generation 
   /* const code = this.route.snapshot.paramMap.get('code');
  this.loadingService.showLoader();

    if (code) {
      this.certService.downloadCertificate(code).subscribe({
        next: (response) => {
          if (response.success) {
                  this.loadingService.hideLoader();

            this.certificateData.set(response.data); 
            console.log('Certificate data loaded:', this.certificateData());
            console.log('response data',response.data);
          } else {
            this.errorMessage.set(response.message);
          }
        },
        error: (err) => {
                this.loadingService.hideLoader();

          console.error('Error loading certificate:', err);
          this.errorMessage.set('Failed to load certificate. Please try again later.');
        }
      });
    }*/
    const code = this.route.snapshot.paramMap.get('code');
  this.loadingService.showLoader();

    if (code) {
      this.certService.downloadCertificateRoadmap(code).subscribe({
        next: (response) => {
          if (response.success) {
                  this.loadingService.hideLoader();

            this.certificateData.set(response.data); 
            console.log('Certificate data loaded:', this.certificateData());
            console.log('response data',response.data);
          } else {
            this.errorMessage.set(response.message);
          }
        },
        error: (err) => {
                this.loadingService.hideLoader();

          console.error('Error loading certificate:', err);
          this.errorMessage.set('Failed to load certificate. Please try again later.');
        }
      });
    }
    
  }

  downloadCertificateAsPDF(): void {
  const element = this.certificateZone?.nativeElement;
    if (!element) {
      console.error('Certificate element not found yet! Dynamic data might still be loading.');
      return;
    }
this.toastr.success('Preparing your certificate for download ', 'Please wait...');
  html2canvas(element, { 
    scale: 2,             
    useCORS: true,         
    allowTaint: true,      
    logging: true,        
    backgroundColor: null  
  }).then((canvas) => {
    const imgData = canvas.toDataURL('image/png');
    
    const pdf = new jsPDF({
      orientation: 'landscape',
      unit: 'px',
      format: 'a4'
    });
      const imgWidth = pdf.internal.pageSize.getWidth();
      const imgHeight = pdf.internal.pageSize.getHeight();

      pdf.addImage(imgData, 'PNG', 0, 0, imgWidth, imgHeight);
            const fileName = `Certificate_${this.fullName() || 'Student'}.pdf`;
      pdf.save(fileName);
    });}


  async shareCertificate() {
  const code = this.route.snapshot.paramMap.get('code');
  if (!code) return;
  const shareUrl = `${window.location.origin}/certificate/${code}`;
  if (navigator.share) {
    try {
      await navigator.share({
        title: 'My GRO Certificate',
        //text: `I completed ${this.certificateData()?.courseTitle}!`,
        url: shareUrl,
      });
      this.toastr.success('Certificate shared successfully!');
    } 
   catch (err) {
      console.log('Share cancelled');
    }
  } else {
    await navigator.clipboard.writeText(shareUrl);
    this.toastr.info('Certificate link copied to clipboard.');
  }
}
 
}
