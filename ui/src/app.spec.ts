import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { beforeEach, describe, expect, it } from 'vitest';
import { AppComponent } from './app';

describe('Management tables', () => {
  let app: AppComponent;
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient()] });
    app = TestBed.runInInjectionContext(() => new AppComponent());
    app.navigate('Generator');
    app.data.set({ Generator: Array.from({length: 23}, (_, i) => ({id:i+1,name:`Generator ${i+1}`,capacityKVA:i+1,isActive:i % 2 === 0})) });
  });
  it('combines trimmed search with the selected status', () => {
    app.search = '  generator 1  ';
    app.statusFilter = 'Inactive';
    expect(app.filtered.map(row => row['id'])).toEqual([10,12,14,16,18]);
    app.resetFilters();
    expect(app.filtered).toHaveLength(23);
  });
  it('sorts numbers numerically and toggles direction without mutating source data', () => {
    app.sort('capacityKVA');
    expect(app.filtered[0]['capacityKVA']).toBe(1);
    app.sort('capacityKVA');
    expect(app.filtered[0]['capacityKVA']).toBe(23);
    expect(app.rows('Generator')[0]['capacityKVA']).toBe(1);
  });
  it('clamps pagination when records disappear and handles empty results', () => {
    app.changePage(2);
    expect(app.pagedRows).toHaveLength(3);
    expect(app.firstRecord).toBe(21);
    app.statusFilter = 'Inactive';
    expect(app.visiblePage).toBe(1);
    expect(app.pagedRows).toHaveLength(1);
    app.search = 'missing';
    expect(app.firstRecord).toBe(0);
    expect(app.lastRecord).toBe(0);
    expect(app.visiblePage).toBe(0);
  });
  it('clears table state when navigating', () => {
    app.search = 'test'; app.statusFilter = 'Active'; app.sort('name'); app.changePage(1);
    app.navigate('Customer');
    expect([app.search, app.statusFilter, app.sortKey, app.pageIndex]).toEqual(['','','',0]);
  });
});
