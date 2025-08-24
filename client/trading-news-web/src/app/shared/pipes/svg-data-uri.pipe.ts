import { Pipe, PipeTransform } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

@Pipe({ name: 'svgDataUri' })
export class SvgDataUriPipe implements PipeTransform {
  constructor(private sanitizer: DomSanitizer) {}

  transform(dataUri?: string | null): SafeHtml | null {
    if (!dataUri) return null;

    const prefix = 'data:image/svg+xml;base64,';
    const b64 = dataUri.startsWith(prefix) ? dataUri.slice(prefix.length) : dataUri;

    try {
      let svg = atob(b64); // decode base64 -> "<svg ...>...</svg>"

      // Force visible stroke color/width even on dark themes:
      svg = svg
        .replace(/stroke='black'/g, "stroke='currentColor'")
        .replace(/stroke-width='1'/g, "stroke-width='1.5'")
        .replace('<polyline ', "<polyline stroke-linecap='round' stroke-linejoin='round' ");

      return this.sanitizer.bypassSecurityTrustHtml(svg);
    } catch {
      return null;
    }
  }
}
