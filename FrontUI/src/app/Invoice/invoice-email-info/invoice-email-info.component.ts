import { Component, Inject, OnDestroy, OnInit, ViewEncapsulation } from '@angular/core';
import { FormArray, FormControl, FormGroup, UntypedFormBuilder, Validators } from '@angular/forms';
import { MatChipInputEvent } from '@angular/material/chips';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Editor, Toolbar } from 'ngx-editor';

import { AddTemplateDialogComponent } from '../add-template-dialog/add-template-dialog.component';
import { EmailInfo } from '../model/email-info';
import { MessageTemplate } from '../model/message-template';
import { MessageTemplateService } from '../services/message-template.service';

@Component({
  selector: 'app-invoice-email-info',
  templateUrl: './invoice-email-info.component.html',
  styleUrls: ['./invoice-email-info.component.scss'],
  encapsulation: ViewEncapsulation.None
})
export class InvoiceEmailInfoComponent implements OnInit, OnDestroy {
  messageTemplates: MessageTemplate[] = [];
  selectedTemplate: MessageTemplate | null = null;
  invoiceId: number;
  editor: Editor;
  toolbar: Toolbar;
  form: FormGroup;

  get emails(): FormArray {
    return this.form.get('emails') as FormArray;
  }

  constructor(
    private messageTemplateService: MessageTemplateService,
    private dialog: MatDialog,
    private dialogRef: MatDialogRef<InvoiceEmailInfoComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any, private formBuilder: UntypedFormBuilder,
  ) {
    let defaultEmails: FormControl[] = [];
    if(data.clientEmail){
      defaultEmails.push(new FormControl(data.clientEmail, [Validators.required, Validators.email]));
    }
    this.toolbar = [
      ['bold', 'italic'],
      ['underline', 'strike'],
      ['code', 'blockquote'],
      ['ordered_list', 'bullet_list'],
      [{ heading: ['h1', 'h2', 'h3', 'h4', 'h5', 'h6'] }],
      ['link', 'image'],
      ['text_color', 'background_color'],
      ['align_left', 'align_center', 'align_right', 'align_justify'],
    ];
    this.form = new FormGroup({
      editorContent: new FormControl(
        { value: "", disabled: false },
      ),
      clientEmail: new FormControl(
        { value: "", disabled: false },
        [Validators.email]
      ),
      emails: this.formBuilder.array(defaultEmails, [Validators.required])
    });

    this.invoiceId = data.invoiceId;
    this.editor = new Editor();
  }

  ngOnInit(): void {
    this.fetchTemplates();
  }

  ngOnDestroy(): void {
    this.editor.destroy();
  }

  fetchTemplates(): void {
    this.messageTemplateService.getlist(this.invoiceId).subscribe(
      (templates) => (this.messageTemplates = templates)
    );
  }

  onTemplateSelect(template: MessageTemplate): void {
    this.selectedTemplate = template;
    this.form.patchValue({
      editorContent: this.selectedTemplate.generatedPattern
    });
  }

  openAddTemplateDialog(): void {
    const dialogRef = this.dialog.open(AddTemplateDialogComponent, {
      width: '70vw',
      height: '70vh',
      maxWidth: '100vw',
      maxHeight: '100vh',
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.fetchTemplates();
      }
    });
  }

  addEmail(event: MatChipInputEvent): void {
    const emailsArray = this.emails;
    const input = event.chipInput.inputElement;
    const value = event.value;

    if ((value || '').trim()) {
      this.form.setErrors(null);
      if (this.form.get('clientEmail')?.valid) {
        emailsArray.push(new FormControl(value.trim(), [Validators.required, Validators.email]));
        emailsArray.updateValueAndValidity();
        if (input) {
          input.value = '';
        }
      }
    }
  }

  removeEmail(email: string): void {
    const emailsArray = this.emails;
    const index = emailsArray.controls.findIndex(
      control => control.value === email
    );

    if (index >= 0) {
      emailsArray.removeAt(index);
      emailsArray.updateValueAndValidity();
    }
  }

  sendReminder(): void {
    const emailsArray = this.emails;

    if (emailsArray.length > 0) {
      const emailInfo = new EmailInfo(
        this.invoiceId,
        this.form.value.editorContent!,
        emailsArray.controls.map(control => control.value)
      );
      this.dialogRef.close(emailInfo);
    } else {
      emailsArray.setErrors({ required: true });
    }
  }
}
