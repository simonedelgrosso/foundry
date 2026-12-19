import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../../app.routes';
import { OwnerSession } from '../../auth/owner-session';
import { ProjectDto } from '../project-contracts';
import { WorkItemDto } from './work-item-contracts';

const project: ProjectDto = {
  id: 8,
  name: 'Client',
  description: 'Customer-facing application.',
  category: 'Web',
  isArchived: false,
};
const item: WorkItemDto = {
  id: 21,
  projectId: project.id,
  type: 'Task',
  title: 'Investigate filter',
  description: 'Open the project.',
  completionCriteria: 'The filter stays selected.',
  status: 'Open',
  priority: 'High',
};

const collection = '/api/projects/8/work-items';
const itemUrl = `${collection}/21`;

describe('Work items on the project detail', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes), provideHttpClient(), provideHttpClientTesting(),
        { provide: OwnerSession, useValue: { signedIn: () => true } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  async function openProject(items: WorkItemDto[] = [], archived = false) {
    const harness = await RouterTestingHarness.create('/projects/8');
    http.expectOne('/api/projects/8').flush({ ...project, isArchived: archived });
    harness.detectChanges();
    await harness.fixture.whenStable();
    http.expectOne(collection).flush(items);
    harness.detectChanges();

    const page = harness.routeNativeElement!;
    for (const dialog of page.querySelectorAll<HTMLDialogElement>(
      'app-project-work-items dialog',
    )) {
      dialog.showModal = () => {
        dialog.open = true;
      };
      dialog.close = () => {
        dialog.open = false;
        dialog.dispatchEvent(new Event('close'));
      };
    }

    return { harness, page };
  }

  function change(field: string, page: HTMLElement, value: string, event: 'input' | 'change') {
    const control = page.querySelector<HTMLInputElement | HTMLSelectElement>(field)!;
    control.value = value;
    control.dispatchEvent(new Event(event, { bubbles: true }));
  }

  function submit(page: HTMLElement) {
    page
      .querySelector('app-project-work-items form')!
      .dispatchEvent(new Event('submit', { cancelable: true }));
  }

  it('marks required work item fields according to create and edit contracts', async () => {
    const { harness, page } = await openProject([item]);
    const dialog = page.querySelector<HTMLDialogElement>('dialog[aria-labelledby="work-item-dialog-title"]')!;
    const expectRequiredFields = (ids: string[]) => {
      expect(dialog.querySelector('.required-fields-note')?.textContent).toContain('Required fields');
      expect([...dialog.querySelectorAll('input[required], textarea[required], select[required]')]
        .map((field) => field.id)).toEqual(ids);
      expect([...dialog.querySelectorAll<HTMLLabelElement>('label')]
        .filter((label) => label.querySelector('.required-marker[aria-hidden="true"]'))
        .map((label) => label.htmlFor)).toEqual(ids);
    };

    page.querySelector<HTMLButtonElement>('.work-items-header button')!.click();
    harness.detectChanges();
    expectRequiredFields(['work-item-title', 'work-item-type']);
    expect(dialog.querySelector<HTMLSelectElement>('#work-item-priority')?.value).toBe('Medium');
    dialog.close();

    page.querySelector<HTMLButtonElement>('button[aria-label="Edit Investigate filter"]')!.click();
    harness.detectChanges();
    expectRequiredFields(['work-item-title', 'work-item-type', 'work-item-status', 'work-item-priority']);
    dialog.close();

    page.querySelector<HTMLButtonElement>('.work-items-header button')!.click();
    harness.detectChanges();
    expectRequiredFields(['work-item-title', 'work-item-type']);
    expect(page.querySelector('.work-item-filters .required-marker')).toBeNull();
  });

  it('creates a bug with default priority and changes the label without clearing text', async () => {
    const { harness, page } = await openProject();
    page.querySelector<HTMLButtonElement>('.work-items-header button')!.click();
    harness.detectChanges();
    change('#work-item-title', page, 'Filter resets', 'input');
    change('#work-item-description', page, 'Open the project.', 'input');
    change('#work-item-type', page, 'Bug', 'change');
    harness.detectChanges();

    expect(page.querySelector('label[for="work-item-description"]')?.textContent).toBe(
      'Steps to reproduce',
    );
    expect(page.querySelector<HTMLTextAreaElement>('#work-item-description')?.value).toBe(
      'Open the project.',
    );
    expect(page.querySelector<HTMLSelectElement>('#work-item-priority')?.value).toBe('Medium');

    submit(page);
    submit(page);
    const request = http.expectOne({ method: 'POST', url: collection });
    expect(request.request.body).toEqual({
      title: 'Filter resets',
      type: 'Bug',
      description: 'Open the project.',
      completionCriteria: '',
      priority: 'Medium',
    });
    request.flush({ ...item, ...request.request.body });
    http
      .expectOne({ method: 'GET', url: collection })
      .flush([{ ...item, ...request.request.body }]);
    harness.detectChanges();
    expect(page.querySelector('.work-item h3')?.textContent).toBe('Filter resets');
  });

  it('edits and deletes with confirmation while retaining both filters', async () => {
    const { harness, page } = await openProject([item]);
    change('#work-item-status-filter', page, 'Open', 'change');
    change('#work-item-priority-filter', page, 'High', 'change');
    harness.detectChanges();
    const filtered = `${collection}?status=Open&priority=High`;
    http.expectOne(filtered).flush([item]);
    harness.detectChanges();

    page.querySelector<HTMLButtonElement>('button[aria-label="Edit Investigate filter"]')!.click();
    harness.detectChanges();
    change('#work-item-type', page, 'Bug', 'change');
    submit(page);
    const update = http.expectOne({ method: 'PUT', url: itemUrl });
    expect(update.request.body).toEqual({
      type: 'Bug',
      title: item.title,
      description: item.description,
      completionCriteria: item.completionCriteria,
      status: item.status,
      priority: item.priority,
    });
    const updated = { ...item, type: 'Bug' };
    update.flush(updated);
    http.expectOne({ method: 'GET', url: filtered }).flush([updated]);
    harness.detectChanges();

    const remove = page.querySelector<HTMLButtonElement>(
      'button[aria-label="Delete Investigate filter"]',
    )!;
    remove.click();
    harness.detectChanges();
    const dialog = page.querySelector<HTMLDialogElement>(
      'dialog[aria-labelledby="work-item-delete-title"]',
    )!;
    expect(dialog.textContent).toContain(item.title);
    dialog.querySelector<HTMLButtonElement>('button:first-child')!.click();
    http.expectNone({ method: 'DELETE', url: itemUrl });
    expect(document.activeElement).toBe(remove);

    remove.click();
    dialog.querySelector<HTMLButtonElement>('button:last-child')!.click();
    http.expectOne({ method: 'DELETE', url: itemUrl }).flush(null);
    http.expectOne({ method: 'GET', url: filtered }).flush([]);
    harness.detectChanges();
    expect(page.textContent).toContain('No work items match the filters.');
    expect(page.querySelector<HTMLSelectElement>('#work-item-status-filter')?.value).toBe('Open');
    expect(page.querySelector<HTMLSelectElement>('#work-item-priority-filter')?.value).toBe('High');
  });

  it('renders work items read-only after archiving', async () => {
    const { page } = await openProject([item], true);
    expect(page.querySelector('.work-item h3')?.textContent).toBe(item.title);
    expect(page.querySelector('.work-items button')).toBeNull();
    expect(page.querySelector('#work-item-status-filter')).not.toBeNull();
  });
});
