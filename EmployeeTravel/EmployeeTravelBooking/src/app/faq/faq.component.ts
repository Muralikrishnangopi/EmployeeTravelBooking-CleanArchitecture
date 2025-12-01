import { Component } from '@angular/core';

@Component({
  selector: 'app-faq',
  templateUrl: './faq.component.html',
  styleUrls: ['./faq.component.css']
})
export class FaqComponent {
  faqs = [
    {
      question: 'How do I submit a travel request?',
      answer:
        'You can submit a travel request by logging into the Employee Travel Request system and filling out the travel request form. Ensure all required details, such as destination, dates, and purpose, are provided.',
      showAnswer: false,
    },
    {
      question: 'What information is required for a travel request?',
      answer:
        'You will need to provide: Purpose of travel, Destination, Travel dates, Mode of transportation, Estimated budget (if applicable).',
      showAnswer: false,
    },
    {
      question: 'Who approves my travel request?',
      answer:
        'Your direct manager or the designated approver will review and approve your travel request. International travel or requests exceeding standard budgets may require additional approval from HR or Finance.',
      showAnswer: false,
    },
    {
      question: 'Can I book travel before getting approval?',
      answer:
        'No, all travel must be pre-approved. Booking travel without approval may result in non-reimbursement of expenses.',
      showAnswer: false,
    },
    {
      question: 'What expenses are covered under the travel policy?',
      answer:
        'Covered expenses include: Transportation (e.g., airfare, train tickets, cabs), Accommodation within approved budgets, Meals within per diem allowances, Internet and parking fees.',
      showAnswer: false,
    },
    {
      question: 'Are personal expenses reimbursed?',
      answer:
        'No, personal expenses, such as entertainment or alcohol, are not reimbursed.',
      showAnswer: false,
    },
    {
      question: 'How do I claim reimbursement for travel expenses?',
      answer:
        'After completing your trip: Submit an expense claim within 7 days via the Employee Travel Request system. Upload valid receipts for all claimed expenses. Await approval and processing, which takes up to 15 business days.',
      showAnswer: false,
    },
    {
      question: 'What should I do in case of emergency travel?',
      answer:
        'Contact your manager and HR immediately. Emergency travel can bypass standard approval timelines but must be documented post-trip.',
      showAnswer: false,
    },
    {
      question: 'What happens if I need to cancel my travel?',
      answer:
        'If you need to cancel, inform your manager and the travel support team as soon as possible. Ensure any bookings are canceled promptly to minimize costs.',
      showAnswer: false,
    },
    {
      question: 'What is the reimbursement timeline?',
      answer:
        'Submit all expense claims within 7 days of trip completion. Reimbursements will be processed within 15 business days after submission and approval.',
      showAnswer: false,
    },
    {
      question: 'Can I choose my preferred mode of transportation?',
      answer:
        'Employees are encouraged to choose cost-effective transportation methods. Preferred modes include flights, trains, or company-approved cab services.',
      showAnswer: false,
    },
    {
      question: 'Is international travel allowed?',
      answer:
        'Yes, international travel is allowed but requires additional approval from HR or Finance.',
      showAnswer: false,
    },
    {
      question: 'What should I do if I lose a receipt?',
      answer:
        'If you lose a receipt, contact the travel support team with proof of payment (e.g., credit card statement) for potential reimbursement.',
      showAnswer: false,
    },
    {
      question: 'What is the meal allowance policy?',
      answer:
        'Employees can either claim meals within the per diem allowance or submit valid receipts for reimbursement.',
      showAnswer: false,
    },
    {
      question: 'What expenses are considered non-reimbursable?',
      answer:
        'Non-reimbursable expenses include personal expenses (e.g., alcohol, entertainment), fines for traffic violations, and expenses without valid receipts or outside policy limits.',
      showAnswer: false,
    },
    {
      question: 'Who do I contact for travel-related support?',
      answer:
        'For support, contact the Travel Support team via: Email: travel.support@company.com or Phone: +1-800-TRAVEL.',
      showAnswer: false,
    },
  ];
  

  toggleAnswer(index: number): void {
    this.faqs[index].showAnswer = !this.faqs[index].showAnswer;
  }
}
