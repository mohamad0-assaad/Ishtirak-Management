import { describe, it, expect } from 'vitest';
import { resources, payload, isAdmin } from './schema';
describe('API contracts', () => {
  it('does not allow payment edits to change financial values', () => {
    const fields = resources.find(r => r.key === 'Payment')!.fields;
    const body = payload(fields, {invoiceId: 4, amount: 80, paymentDate:'2026-11-16',paymentMethod:'Cash',referenceNumber:'',notes:''}, true);
    expect(body).toEqual({paymentDate:'2026-11-16',paymentMethod:'Cash',referenceNumber:null,notes:null});
  });
  it('keeps subscription and billing period only on invoice creation', () => {
    const fields = resources.find(r => r.key === 'Invoice')!.fields;
    const model = {subscriptionId:2,billingYear:2026,billingMonth:11,issueDate:'2026-11-01',dueDate:'2026-11-30'};
    expect(payload(fields,model,false)['subscriptionId']).toBe(2);
    expect(payload(fields,model,true)).toEqual({issueDate:'2026-11-01',dueDate:'2026-11-30',notes:null});
  });
  it('preserves false and zero in subscription updates', () => {
    const fields = resources.find(r => r.key === 'Subscription')!.fields;
    const body = payload(fields,{isActive:false,monthlyPrice:0,endDate:''},true);
    expect(body['isActive']).toBe(false); expect(body['monthlyPrice']).toBe(0); expect(body['endDate']).toBeNull();
  });
});
describe('role-aware controls', () => {
  const token = (roles: unknown) => 'header.' + btoa(JSON.stringify({'http://schemas.microsoft.com/ws/2008/06/identity/claims/role':roles})) + '.signature';
  it('recognizes single and multiple Admin claims', () => { expect(isAdmin(token('Admin'))).toBe(true); expect(isAdmin(token(['User','Admin']))).toBe(true); });
  it('does not give edit access to non-admin or invalid tokens', () => { expect(isAdmin(token('User'))).toBe(false); expect(isAdmin('invalid')).toBe(false); });
});
