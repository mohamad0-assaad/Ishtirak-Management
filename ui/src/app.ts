import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { resources, Resource, Row, label, payload, isAdmin } from './schema';

@Component({ selector:'app-root', standalone:true, imports:[CommonModule, FormsModule], templateUrl:'./app.html' })
export class AppComponent {
  private http = inject(HttpClient);
  resources = resources; label = label;
  session = signal<Row | null>(this.restore());
  data = signal<Record<string, Row[]>>({});
  page = signal('Overview'); busy = signal(false); saving = signal(false);
  error = signal(''); notice = signal(''); search = ''; statusFilter = ''; sortKey = ''; sortDescending = false; pageIndex = 0; pageSize = 10; email = ''; password = '';
  editor = signal(false); editingId: number | null = null; model: Row = {};
  deleting = signal<Row | null>(null);
  constructor() { if (this.session()) void this.load(); }
  restore(): Row | null { try { const value = JSON.parse(sessionStorage.getItem('ishtirak-session') || 'null'); return value?.tokenData?.token && Date.parse(value.tokenData.expiration) > Date.now() ? value : null; } catch { return null; } }
  get admin() { return isAdmin(this.session()?.['tokenData']?.token || ''); }
  get current(): Resource { return resources.find(r => r.key === this.page()) || resources[0]; }
  rows(key: string): Row[] { return this.data()[key] || []; }
  get statusKey() { return this.current.columns.includes('isActive') ? 'isActive' : this.current.columns.includes('status') ? 'status' : ''; }
  get statusOptions(): string[] { return this.statusKey === 'isActive' ? ['Active', 'Inactive'] : [...new Set(this.rows(this.current.key).map(row => String(row['status'])))].sort(); }
  get filtered() {
    const query = this.search.trim().toLowerCase();
    const rows = this.rows(this.current.key).filter(row => this.current.columns.some(key => this.display(row,key).toLowerCase().includes(query)) && (!this.statusFilter || this.display(row,this.statusKey) === this.statusFilter));
    return this.sortKey ? rows.sort((a,b) => {
      const left = a[this.sortKey], right = b[this.sortKey];
      const order = typeof left === 'number' && typeof right === 'number' ? left - right : String(left ?? '').localeCompare(String(right ?? ''), undefined, {numeric:true});
      return this.sortDescending ? -order : order;
    }) : rows;
  }
  get pageCount() { return Math.max(1, Math.ceil(this.filtered.length / this.pageSize)); }
  get visiblePage() { return Math.min(this.pageIndex, this.pageCount - 1); }
  get pagedRows() { return this.filtered.slice(this.visiblePage * this.pageSize, (this.visiblePage + 1) * this.pageSize); }
  get firstRecord() { return this.filtered.length ? this.visiblePage * this.pageSize + 1 : 0; }
  get lastRecord() { return Math.min((this.visiblePage + 1) * this.pageSize, this.filtered.length); }
  resetFilters() { this.search = ''; this.statusFilter = ''; this.pageIndex = 0; }
  sort(key: string) { this.sortDescending = this.sortKey === key && !this.sortDescending; this.sortKey = key; this.pageIndex = 0; }
  changePage(delta: number) { this.pageIndex = Math.max(0, Math.min(this.pageCount - 1, this.visiblePage + delta)); }
  get fields() { return this.current.fields.filter(f => !(this.editingId && f.createOnly)); }
  get balances() { const totals: Record<string, number> = {}; for (const row of this.rows('Invoice')) totals[row['currency']] = (totals[row['currency']] || 0) + row['remainingAmount']; return Object.entries(totals); }
  countActive(key: string) { return this.rows(key).filter(r => r['isActive']).length; }
  async request(method: string, path: string, body?: unknown) {
    const token = this.session()?.['tokenData']?.token;
    return firstValueFrom(this.http.request<any>(method, '/api/' + path, { body, headers: token ? new HttpHeaders({Authorization: 'Bearer ' + token}) : undefined }));
  }
  fail(error: unknown) {
    const e = error as HttpErrorResponse;
    if (e.status === 401 && this.session()) { this.logout(); this.error.set('Your session expired. Please sign in again.'); return; }
    this.error.set(e.error?.errors ? Object.values(e.error.errors).flat().join(' ') : e.error?.message || e.error?.title || (e.status === 403 ? 'You do not have permission for this action.' : e.status === 0 ? 'Cannot reach the API. Check that it is running on https://localhost:7188.' : 'The request failed. Please try again.'));
  }
  async login() {
    this.busy.set(true); this.error.set('');
    try { const user = await this.request('POST','User/login',{email:this.email,password:this.password}); if (!user?.tokenData?.token) throw new Error('Missing token'); this.session.set(user); sessionStorage.setItem('ishtirak-session',JSON.stringify(user)); this.password=''; await this.load(); } catch(e) { this.fail(e); } finally { this.busy.set(false); }
  }
  logout() { sessionStorage.removeItem('ishtirak-session'); this.session.set(null); this.data.set({}); this.navigate('Overview'); this.editor.set(false); this.deleting.set(null); this.notice.set(''); this.error.set(''); }
  async load() {
    this.busy.set(true); this.error.set('');
    try { const results = await Promise.all(resources.map(async r => [r.key, await this.request('GET',r.key)] as const)); if (this.session()) this.data.set(Object.fromEntries(results)); } catch(e) { this.fail(e); } finally { this.busy.set(false); }
  }
  navigate(key: string) { this.page.set(key); this.resetFilters(); this.sortKey = ''; this.sortDescending = false; this.notice.set(''); }
  open(row?: Row) {
    this.error.set(''); this.editingId = row?.['id'] ?? null;
    this.model = { isActive:true, currency:'USD', paymentMethod:'Cash', billingYear:new Date().getFullYear(),billingMonth:new Date().getMonth()+1 };
    for (const f of this.current.fields) {
      if (row) this.model[f.key] = f.type === 'date' ? row[f.key]?.slice(0,10) || '' : row[f.key];
      else if (f.type === 'date' && f.required) this.model[f.key] = new Date().toLocaleDateString('en-CA');
    }
    this.editor.set(true);
  }
  optionLabel(row: Row): string { return row['name'] || row['invoiceNumber'] || `${row['customerName']} · ${row['generatorName']} · #${row['id']}`; }
  async save() {
    this.saving.set(true); this.error.set('');
    try { await this.request(this.editingId ? 'PUT' : 'POST',this.current.key + (this.editingId ? '/' + this.editingId : ''),payload(this.current.fields,this.model,!!this.editingId)); this.editor.set(false); this.notice.set('Saved successfully.'); await this.load(); } catch(e) { this.fail(e); } finally { this.saving.set(false); }
  }
  async remove() {
    this.saving.set(true); this.error.set('');
    try { await this.request('DELETE',this.current.key+'/'+this.deleting()?.['id']); this.deleting.set(null); this.notice.set('Record deleted.'); await this.load(); } catch(e) { this.fail(e); } finally { this.saving.set(false); }
  }
  display(row: Row,key: string): string {
    const value = row[key]; if (value === null || value === undefined || value === '') return '—';
    if (typeof value === 'boolean') return value ? 'Active' : 'Inactive';
    if (key.endsWith('Date')) return new Date(value).toLocaleDateString();
    if (['amount','monthlyPrice','remainingAmount'].includes(key)) return Number(value).toLocaleString(undefined,{minimumFractionDigits:2,maximumFractionDigits:2});
    return String(value);
  }
}
