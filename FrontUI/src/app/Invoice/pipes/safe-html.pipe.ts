import { Pipe, PipeTransform } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

@Pipe({ name: 'safeHtml' })
export class SafeHtmlPipe implements PipeTransform {
  constructor(private sanitizer: DomSanitizer) {}
  transform(value: string): SafeHtml {
    if (!value) return value;

    const transformedValue = value.replace(/{{(.*?)}}/g, (_, p1) => {
        return `<span class="token-item">${p1.trim()}</span>`;
    });

    return this.sanitizer.bypassSecurityTrustHtml(transformedValue);
  }
}
