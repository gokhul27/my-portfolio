export interface ContactMessage {
  id: number;
  name: string;
  email: string;
  subject: string;
  message: string;
  isRead: boolean;
  createdAtUtc: string;
}

export interface SubmitContactMessageRequest {
  name: string;
  email: string;
  subject: string;
  message: string;
}
