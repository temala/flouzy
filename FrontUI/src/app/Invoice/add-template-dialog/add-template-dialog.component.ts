import { CdkDragDrop, DropListOrientation } from '@angular/cdk/drag-drop';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { Editor, Toolbar, Validators } from 'ngx-editor';

import { MessageTemplate } from '../model/message-template';
import { MessageTemplateService } from '../services/message-template.service';
import { Token } from '../model/token';

@Component({
  selector: 'app-add-template-dialog',
  templateUrl: './add-template-dialog.component.html',
  styleUrls: ['./add-template-dialog.component.scss']
})
export class AddTemplateDialogComponent implements OnInit, OnDestroy {
  template: string = '';
  tokens: Token[] = [];
  editor: Editor;
  toolbar: Toolbar = [
    ['bold', 'italic'],
    ['underline', 'strike'],
    ['code', 'blockquote'],
    ['ordered_list', 'bullet_list'],
    [{ heading: ['h1', 'h2', 'h3', 'h4', 'h5', 'h6'] }],
    ['link', 'image'],
    ['text_color', 'background_color'],
    ['align_left', 'align_center', 'align_right', 'align_justify'],
  ];

  form = new FormGroup({
    label: new FormControl('', Validators.required()),
    editorContent: new FormControl('', Validators.required())
  });

  constructor(
    private dialogRef: MatDialogRef<AddTemplateDialogComponent>,
    private messageTemplateService: MessageTemplateService
  ) {
    this.editor = new Editor();
  }

  ngOnInit(): void {
    this.messageTemplateService.getTokens().subscribe((result) => this.tokens = result);
  }

  ngOnDestroy(): void {
    this.editor.destroy();
  }

  onPatternDrop(event: CdkDragDrop<string[]>): void {
    const droppedToken = event.item.data;
    this.form.patchValue({ editorContent: this.form.value.editorContent + droppedToken });
  }

  saveTemplate(): void {
    const newTemplate: MessageTemplate = {
      id: 0,
      label: this.form.value.label!,
      pattern: this.form.value.editorContent!,
      generatedPattern: this.form.value.editorContent!
    };

    this.messageTemplateService.Add(newTemplate).subscribe(
      (template) => {
        this.dialogRef.close(template);
      }
    );
  }
}
