import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

interface MembershipPlan {
  name: string;
  price: number;
  currency: string;
  period: string;
  description: string;
  highlight?: string;
}

@Component({
  selector: 'app-membership',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './membership.html'
})
export class MembershipComponent implements OnInit {
  quote = '';
  quotes: string[] = [
    "The best workout is the one you actually do.",
    "Small steps every day lead to big changes.",
    "Stronger every session, not overnight.",
    "Discipline beats motivation every single time.",
    "Health is an investment, not an expense."
  ];

  membershipPlans: MembershipPlan[] = [
    {
      name: 'Daily pass',
      price: 10,
      currency: 'KM',
      period: 'day',
      description: 'Ideal if you just want a single training session.'
    },
    {
      name: 'Standard',
      price: 70,
      currency: 'KM',
      period: 'month',
      description: 'Full gym access for regular training and consistent progress.',
      highlight: 'Most popular'
    },
    {
      name: 'Student',
      price: 50,
      currency: 'KM',
      period: 'month',
      description: 'Discounted membership for students with a valid student ID.',
      highlight: 'Student deal'
    }
  ];

  ngOnInit(): void {
    this.quote = this.quotes[Math.floor(Math.random() * this.quotes.length)];
  }
}