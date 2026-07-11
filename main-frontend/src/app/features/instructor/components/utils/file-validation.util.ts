export interface FileValidationResult {
  valid: boolean;
  message?: string;
}

export class FileValidation {
  static image(file: File): FileValidationResult {
    const allowed = ['image/jpeg', 'image/png'];

    if (!allowed.includes(file.type)) {
      return {
        valid: false,
        message: 'Only JPG and PNG files are allowed.',
      };
    }

    if (file.size > 10 * 1024 * 1024) {
      return {
        valid: false,
        message: 'Maximum image size is 10 MB.',
      };
    }

    return { valid: true };
  }

  static pdf(file: File): FileValidationResult {
    if (file.type !== 'application/pdf') {
      return {
        valid: false,
        message: 'Only PDF files are allowed.',
      };
    }

    if (file.size > 10 * 1024 * 1024) {
      return {
        valid: false,
        message: 'Maximum PDF size is 10 MB.',
      };
    }

    return { valid: true };
  }

  static video(file: File): FileValidationResult {
    const allowed = ['video/mp4', 'video/quicktime'];

    if (!allowed.includes(file.type)) {
      return {
        valid: false,
        message: 'Only MP4 and MOV files are allowed.',
      };
    }

    if (file.size > 100 * 1024 * 1024) {
      return {
        valid: false,
        message: 'Maximum video size is 100 MB.',
      };
    }

    return { valid: true };
  }
}
