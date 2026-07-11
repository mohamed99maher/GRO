import { Component } from '@angular/core';

@Component({
  selector: 'app-assessment-tips',
  imports: [],
  templateUrl: './assessment-tips.html',
  styleUrl: './assessment-tips.css',
})
export class AssessmentTips {
    readonly tips = [
    { id: 1, text: 'The assessment duration is 30 minutes.' },
    { id: 2, text: 'Please make sure you are in a quiet environment and ready before starting the test.' },
    { id: 3, text: 'Adaptive assessment to identify your skill level.' },
    { id: 4, text: 'Get a personalized learning roadmap.' }
  ];
}
