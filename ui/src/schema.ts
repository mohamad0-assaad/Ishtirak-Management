export type Row = Record<string, any>;
export interface Field { key: string; label: string; type?: string; required?: boolean; min?: number; max?: number; length?: number; source?: string; options?: string[]; createOnly?: boolean; }
export interface Resource { key: string; title: string; singular: string; icon: string; columns: string[]; fields: Field[]; }
const name: Field = { key: 'name', label: 'Name', required: true, length: 150 };
const notes: Field = { key: 'notes', label: 'Notes', length: 500 };
const active: Field = { key: 'isActive', label: 'Active', type: 'checkbox' };
const price: Field = { key: 'monthlyPrice', label: 'Monthly price', type: 'number', min: 0, required: true };
const currency: Field = { key: 'currency', label: 'Currency', options: ['USD', 'LBP'], required: true };
const date = (key: string, label: string, required = true): Field => ({ key, label, type: 'date', required });
const relation = (key: string, label: string, source: string, createOnly = false): Field => ({ key, label, source, required: true, createOnly });
export const resources: Resource[] = [
  { key: 'Customer', title: 'Customers', singular: 'customer', icon: '◉', columns: ['name', 'phoneNumber', 'address', 'email'], fields: [name, {key:'phoneNumber',label:'Phone number',required:true,length:30}, {key:'address',label:'Address',required:true,length:250}, {key:'email',label:'Email',type:'email',length:150}, notes] },
  { key: 'Generator', title: 'Generators', singular: 'generator', icon: 'ϟ', columns: ['name', 'location', 'capacityKVA', 'isActive'], fields: [name,{key:'location',label:'Location',required:true,length:250},{key:'capacityKVA',label:'Capacity (kVA)',type:'number',min:0.01,max:99999999.99,required:true},active,{key:'description',label:'Description',length:500}] },
  { key:'SubscriptionPlan',title:'Plans',singular:'plan',icon:'▦',columns:['name','amperage','monthlyPrice','currency','isActive'],fields:[name,{key:'amperage',label:'Amperage',type:'number',min:1,required:true},price,currency,active,{key:'description',label:'Description',length:500}] },
  { key:'Subscription',title:'Subscriptions',singular:'subscription',icon:'↻',columns:['customerName','generatorName','subscriptionPlanName','monthlyPrice','currency','isActive'],fields:[relation('customerId','Customer','Customer'),relation('generatorId','Generator','Generator'),relation('subscriptionPlanId','Plan','SubscriptionPlan'),date('startDate','Start date'),date('endDate','End date',false),price,currency,active,notes] },
  { key:'Invoice',title:'Invoices',singular:'invoice',icon:'▤',columns:['invoiceNumber','customerName','amount','currency','remainingAmount','dueDate','status'],fields:[relation('subscriptionId','Subscription','Subscription',true),{key:'billingYear',label:'Billing year',type:'number',min:2000,max:9999,required:true,createOnly:true},{key:'billingMonth',label:'Billing month',type:'number',min:1,max:12,required:true,createOnly:true},date('issueDate','Issue date'),date('dueDate','Due date'),notes] },
  { key:'Payment',title:'Payments',singular:'payment',icon:'↗',columns:['invoiceNumber','customerName','amount','currency','paymentDate','paymentMethod'],fields:[relation('invoiceId','Invoice','Invoice',true),{key:'amount',label:'Amount',type:'number',min:0.01,required:true,createOnly:true},date('paymentDate','Payment date'),{key:'paymentMethod',label:'Payment method',options:['Cash','BankTransfer','Card'],required:true},{key:'referenceNumber',label:'Reference number',length:100},notes] }
];
export function label(key: string): string { return key.replace(/([A-Z])/g, ' $1').replace(/^./, c => c.toUpperCase()); }
export function payload(fields: Field[], model: Row, editing: boolean): Row {
  return Object.fromEntries(fields.filter(f => !(editing && f.createOnly)).map(f => [f.key, model[f.key] === '' || model[f.key] === undefined ? null : model[f.key]]));
}
export function isAdmin(token: string): boolean {
  try { const claims = JSON.parse(atob(token.split('.')[1].replace(/-/g,'+').replace(/_/g,'/'))); const roles = claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ?? claims.role; return (Array.isArray(roles) ? roles : [roles]).includes('Admin'); } catch { return false; }
}
