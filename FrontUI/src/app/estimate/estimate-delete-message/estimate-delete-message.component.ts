import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

import { EstimateListItem } from '../model/estimate-list-item';
import { EstimateEventsService } from '../services/estimate-events.service';
import { EstimateService } from '../services/estimate.service';

@Component({
  selector: 'app-estimate-delete-message',
  templateUrl: './estimate-delete-message.component.html',
  styleUrls: ['./estimate-delete-message.component.scss']
})
export class EstimateDeleteMessageComponent implements OnInit {

  constructor(private estimateServices: EstimateService, private eventsServices: EstimateEventsService, @Inject(MAT_DIALOG_DATA) public estimateToDelete: EstimateListItem, private dialogRef: MatDialogRef<EstimateDeleteMessageComponent>,) {
  }

  ngOnInit(): void {
  }

  onDelete() {
    this.estimateServices.Delete(this.estimateToDelete.id).subscribe(_ => {
      this.eventsServices.EstimateDeleted.emit(this.estimateToDelete);
      this.dialogRef.close();
    }
    );
  }

}
