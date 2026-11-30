import {
  Directive,
  ElementRef,
  inject,
  AfterViewInit,
  OnDestroy,
  HostListener
} from '@angular/core';

@Directive({
  selector: 'dialog[appModal]',
  standalone: true
})
export class ModalDirective
  implements AfterViewInit, OnDestroy {

  private readonly dialog: ElementRef<HTMLDialogElement> =
    inject(ElementRef);

  ngAfterViewInit(): void {

    const element = this.dialog.nativeElement;

    if (!element.open) {

      element.showModal();

    }

  }

  @HostListener('cancel', ['$event'])
  onCancel(event: Event): void {

    event.preventDefault();

    const closeButton =
      this.dialog.nativeElement.querySelector(
        '[data-modal-close]'
      );

    if (
      closeButton instanceof HTMLButtonElement &&
      !closeButton.disabled
    ) {

      closeButton.click();

    }

  }

  ngOnDestroy(): void {

    const element = this.dialog.nativeElement;

    if (element.open) {

      element.close();

    }

  }

}
