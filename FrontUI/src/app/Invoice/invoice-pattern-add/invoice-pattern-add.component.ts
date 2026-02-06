import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { Component, OnInit } from '@angular/core';
import { MatDialogRef, } from '@angular/material/dialog';
import { InvoicePatternService } from '../services/invoice-pattern.service';
import { InvoicePattern } from '../model/invoice-pattern';
import { InvoicePatternEventsService } from '../services/invoice-pattern-events.service';
import { Token } from '../model/token';

@Component({
  selector: 'app-pattern-creator',
  templateUrl: './invoice-pattern-add.component.html',
  styleUrls: ['./invoice-pattern-add.component.scss']
})
export class InvoicePatternAddComponent implements OnInit {
  tokens: Token[] = [];

  patternInputValue: string = '';
  patternLabel: string = '';
  errorMessage: string | null = null;


  constructor(public dialogRef: MatDialogRef<InvoicePatternAddComponent>,
    private patternService: InvoicePatternService,
    private eventsServices: InvoicePatternEventsService) {
  }

  ngOnInit(): void {
    this.patternService.getTokens().subscribe((result)=> this.tokens = result);
  }

  onPatternDrop(event: CdkDragDrop<string[]>): void {
    const droppedToken = event.item.data;
    this.patternInputValue += droppedToken;
  }

  savePattern() {
    const containsCounter = this.patternInputValue.includes('{counter}');

    if (containsCounter) {
      this.errorMessage = null;
      var pattern = new InvoicePattern(0, this.patternLabel, this.patternInputValue,this.patternInputValue);
      this.patternService.Add(pattern).subscribe((result)=>{
        this.eventsServices.InvoicePatternCreated.emit(result);
        return this.onClose(result);
      },(error)=>this.errorMessage = error);
    } else {
      this.errorMessage = $localize`Le token {counter} est obligatoire dans le modèle.`;
    }
  }

  onClose(pattern): void {
    this.dialogRef.close(pattern);
  }
}
