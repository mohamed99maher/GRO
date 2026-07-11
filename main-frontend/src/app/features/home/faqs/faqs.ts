import { Component, signal } from '@angular/core';

interface FaqItem {
  question: string;
  answer: string;
  open: boolean;
}

@Component({
  selector: 'app-faqs',
  imports: [],
  templateUrl: './faqs.html',
  styleUrl: './faqs.css',
})
export class FAQs {
  faqItems = signal<FaqItem[]>([
    {
      question: 'How does the AI personalize my road map?',
      answer:
        'The AI assesses your current level, identifies skill gaps, and understands your learning goals. It then builds a customized roadmap designed around your needs, helping you focus on the skills that matter most and progress at your own pace.',
      open: false,
    },
    {
      question: 'What AI solutions does GRO provide for educational institutions?',
      answer:
        'GRO provides schools and universities with a powerful AI-driven learning platform that transforms their educational content into an intelligent, personalized learning experience. Students can access their institution\'s courses anytime, receive AI-powered guidance, study smarter, identify skill gaps, and learn at their own pace. For institutions, GRO enhances student engagement, improves learning outcomes, and adds a modern, innovative layer to education-making it a valuable addition to any learning environment.',
      open: false,
    },
    {
      question: 'How can I access the content for free?',
      answer:
        'GRO makes quality education accessible to everyone. Explore a wide range of career-focused courses and learning paths designed to help you develop real-world skills. You can access content through an affordable subscription, unlock learning by watching ads, or purchase only the courses you need-giving you complete flexibility to learn your way.',
      open: false,
    },
    {
      question: 'What should I know before starting the AI Assessment?',
      answer:
        'Your first AI Assessment is free. It helps GRO identify your current level and build a personalized roadmap for your learning journey. Additional assessments can be unlocked through a subscription or by redeeming the learning points you earn on the platform.',
      open: false,
    },
    {
      question: 'Who are the Featured Roadmaps for?',
      answer:
        'Featured Roadmaps are ideal for beginners. They provide a structured learning path that helps you develop the skills required by the job market and become career-ready faster.',
      open: false,
    },
  ]);

  toggleFAQ(index: number) {
    this.faqItems.update((items) =>
      items.map((item, i) => (i === index ? { ...item, open: !item.open } : item))
    );
  }
}
