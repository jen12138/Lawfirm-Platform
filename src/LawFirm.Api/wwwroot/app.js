const modules = {
  clients: {
    title: "Clients",
    endpoint: "/api/clients",
    newLabel: "+ New Client",
    listTitle: "Client Register",
    keyword: "Name, email, phone, code",
    typeLabel: "Type",
    typeOptions: ["Individual", "Organization"],
    statusOptions: ["NewIntake", "ActiveClient", "InactiveClient", "OnHold", "Archived"],
    toggleLabel: "Include archived",
    metrics: ["Total", "Organizations", "Individuals", "Archived"],
    fields: [
      ["clientType", "Client type", "select", ["Individual", "Organization"], true],
      ["status", "Status", "select", ["NewIntake", "ActiveClient", "InactiveClient", "OnHold", "Archived"], true],
      ["firstName", "First name"], ["lastName", "Last name"], ["preferredName", "Preferred name"],
      ["dateOfBirth", "Date of birth", "date"], ["organizationName", "Organization name"],
      ["tradingName", "Trading name"], ["companyNumber", "Company number"], ["email", "Email", "email"],
      ["phone", "Phone"], ["addressLine1", "Address line 1"], ["addressLine2", "Address line 2"],
      ["city", "City"], ["state", "State"], ["postcode", "Postcode"], ["country", "Country"],
      ["internalNotesSummary", "Internal notes", "textarea"]
    ],
    makePayload: data => ({
      clientType: data.clientType, status: data.status, firstName: data.firstName, lastName: data.lastName,
      preferredName: data.preferredName, dateOfBirth: data.dateOfBirth, organizationName: data.organizationName,
      tradingName: data.tradingName, companyNumber: data.companyNumber, email: data.email, phone: data.phone,
      address: {
        addressLine1: data.addressLine1, addressLine2: data.addressLine2, city: data.city,
        state: data.state, postcode: data.postcode, country: data.country
      },
      internalNotesSummary: data.internalNotesSummary
    }),
    values: item => ({ ...item, ...(item.address || {}) }),
    name: item => item.displayName,
    sub: item => `${item.clientCode} / ${item.clientType}`,
    meta: item => `${item.email || "No email"} / ${item.phone || "No phone"}`,
    actions: item => item.isArchived
      ? [["Restore", `/api/clients/${item.id}/restore`, "POST"]]
      : [["Archive", `/api/clients/${item.id}/archive`, "POST", "danger-button"]],
    metricValues: rows => [
      rows.length,
      rows.filter(x => x.clientType === "Organization").length,
      rows.filter(x => x.clientType === "Individual").length,
      rows.filter(x => x.status === "Archived").length
    ],
    details: item => [
      ["Client code", item.clientCode], ["Type", item.clientType], ["Status", item.status],
      ["Email", item.email], ["Phone", item.phone], ["Address", formatAddress(item.address)],
      ["Notes", item.internalNotesSummary]
    ],
    contacts: true
  },
  matters: {
    title: "Matters",
    endpoint: "/api/matters",
    newLabel: "+ New Matter",
    listTitle: "Matter Register",
    keyword: "Matter title, code, client",
    typeLabel: "Client",
    statusOptions: ["Open", "OnHold", "Closed", "Archived"],
    metrics: ["Total", "Open", "On hold", "Closed"],
    fields: [
      ["clientId", "Client", "selectClients", null, true], ["title", "Title"], ["matterType", "Matter type", "select", ["Commercial", "Family", "Property", "Litigation", "Estate", "Other"], true],
      ["status", "Status", "select", ["Open", "OnHold", "Closed", "Archived"], true], ["responsibleLawyer", "Responsible lawyer"],
      ["openedOn", "Opened on", "date"], ["closedOn", "Closed on", "date", null, false, true], ["description", "Description", "textarea"]
    ],
    makePayload: data => ({ clientId: Number(data.clientId), title: data.title, matterType: data.matterType, status: data.status, responsibleLawyer: data.responsibleLawyer, openedOn: data.openedOn, closedOn: data.closedOn, description: data.description }),
    name: item => item.title,
    sub: item => `${item.matterCode} / ${item.clientName}`,
    meta: item => `${item.matterType} / ${item.responsibleLawyer}`,
    actions: item => item.status === "Closed" ? [] : [["Close", `/api/matters/${item.id}/close`, "POST"]],
    metricValues: rows => [rows.length, rows.filter(x => x.status === "Open").length, rows.filter(x => x.status === "OnHold").length, rows.filter(x => x.status === "Closed").length],
    details: item => [["Matter code", item.matterCode], ["Client", item.clientName], ["Type", item.matterType], ["Status", item.status], ["Responsible lawyer", item.responsibleLawyer], ["Opened", item.openedOn], ["Closed", item.closedOn], ["Description", item.description]]
  },
  tasks: {
    title: "Tasks",
    endpoint: "/api/tasks",
    newLabel: "+ New Task",
    listTitle: "Task Board",
    keyword: "",
    typeLabel: "Matter",
    statusOptions: ["Todo", "InProgress", "Waiting", "Completed", "Cancelled"],
    metrics: ["Total", "Todo", "In progress", "Completed"],
    fields: [
      ["matterId", "Matter", "selectMatters", null, true], ["title", "Title"], ["assignedTo", "Assigned to"],
      ["priority", "Priority", "select", ["Low", "Normal", "High", "Urgent"], true],
      ["status", "Status", "select", ["Todo", "InProgress", "Waiting", "Completed", "Cancelled"], true],
      ["dueDate", "Due date", "date"], ["description", "Description", "textarea"]
    ],
    makePayload: data => ({ matterId: Number(data.matterId), title: data.title, assignedTo: data.assignedTo, priority: data.priority, status: data.status, dueDate: data.dueDate, description: data.description }),
    name: item => item.title,
    sub: item => item.matterTitle,
    meta: item => `${item.priority} / due ${item.dueDate || "not set"} / ${item.assignedTo}`,
    actions: item => item.status === "Completed" ? [] : [["Complete", `/api/tasks/${item.id}/complete`, "POST"]],
    metricValues: rows => [rows.length, rows.filter(x => x.status === "Todo").length, rows.filter(x => x.status === "InProgress").length, rows.filter(x => x.status === "Completed").length],
    details: item => [["Matter", item.matterTitle], ["Priority", item.priority], ["Status", item.status], ["Assigned to", item.assignedTo], ["Due date", item.dueDate], ["Completed at", item.completedAt], ["Description", item.description]]
  },
  deadlines: {
    title: "Deadlines",
    endpoint: "/api/deadlines",
    newLabel: "+ New Deadline",
    listTitle: "Deadline Calendar",
    keyword: "",
    typeLabel: "Matter",
    statusOptions: ["Upcoming", "DueSoon", "Met", "Missed", "Cancelled"],
    toggleLabel: "Critical only",
    metrics: ["Total", "Critical", "Due soon", "Met"],
    fields: [
      ["matterId", "Matter", "selectMatters", null, true], ["title", "Title"],
      ["status", "Status", "select", ["Upcoming", "DueSoon", "Met", "Missed", "Cancelled"], true],
      ["dueDate", "Due date", "date", null, true], ["jurisdiction", "Jurisdiction"], ["isCritical", "Critical", "checkbox"],
      ["notes", "Notes", "textarea"]
    ],
    makePayload: data => ({ matterId: Number(data.matterId), title: data.title, status: data.status, dueDate: data.dueDate, jurisdiction: data.jurisdiction, isCritical: data.isCritical === true, notes: data.notes }),
    name: item => item.title,
    sub: item => item.matterTitle,
    meta: item => `${item.status} / due ${item.dueDate} / ${item.jurisdiction || "No jurisdiction"}`,
    actions: item => item.status === "Met" ? [] : [["Mark met", `/api/deadlines/${item.id}/mark-met`, "POST"]],
    metricValues: rows => [rows.length, rows.filter(x => x.isCritical).length, rows.filter(x => x.status === "DueSoon").length, rows.filter(x => x.status === "Met").length],
    details: item => [["Matter", item.matterTitle], ["Status", item.status], ["Due date", item.dueDate], ["Jurisdiction", item.jurisdiction], ["Critical", item.isCritical ? "Yes" : "No"], ["Notes", item.notes]]
  },
  documents: {
    title: "Documents",
    endpoint: "/api/documents",
    newLabel: "+ New Document",
    listTitle: "Document Register",
    keyword: "Title or document type",
    typeLabel: "Matter",
    statusOptions: ["Draft", "Review", "Final", "Filed", "Archived"],
    metrics: ["Total", "Draft", "Review", "Final/File"],
    fields: [
      ["matterId", "Matter", "selectMatters", null, true], ["title", "Title"], ["documentType", "Document type"],
      ["status", "Status", "select", ["Draft", "Review", "Final", "Filed", "Archived"], true],
      ["storageReference", "Storage reference"], ["notes", "Notes", "textarea"]
    ],
    makePayload: data => ({ matterId: Number(data.matterId), title: data.title, documentType: data.documentType, status: data.status, storageReference: data.storageReference, notes: data.notes }),
    name: item => item.title,
    sub: item => item.matterTitle,
    meta: item => `${item.documentType} / ${item.status}`,
    actions: item => item.status === "Archived" ? [] : [["Archive", `/api/documents/${item.id}/archive`, "POST", "danger-button"]],
    metricValues: rows => [rows.length, rows.filter(x => x.status === "Draft").length, rows.filter(x => x.status === "Review").length, rows.filter(x => x.status === "Final" || x.status === "Filed").length],
    details: item => [["Matter", item.matterTitle], ["Type", item.documentType], ["Status", item.status], ["Storage", item.storageReference], ["Notes", item.notes]]
  }
};

const state = { module: "clients", rows: [], selected: null, lookups: { clients: [], matters: [] } };
const $ = selector => document.querySelector(selector);

const els = {
  title: $("#moduleTitle"), eyebrow: $("#moduleEyebrow"), newBtn: $("#newClientBtn"),
  keyword: $("#keywordInput"), type: $("#typeFilter"), status: $("#statusFilter"), toggle: $("#includeArchived"),
  typeLabel: $("#typeFilterLabel"), toggleLabel: $("#toggleLabel"), listTitle: $("#listTitle"),
  list: $("#clientList"), resultCount: $("#resultCount"), empty: $("#emptyState"), detail: $("#detailView"),
  detailCode: $("#detailCode"), detailName: $("#detailName"), detailActions: $("#detailActions"),
  overview: $("#overviewTab"), contacts: $("#contactsTab"), edit: $("#editTab"),
  dialog: $("#clientDialog"), form: $("#clientForm"), formTitle: $("#formTitle"), formFields: $("#clientFormFields"),
  contactDialog: $("#contactDialog"), contactForm: $("#contactForm"), toast: $("#toast"),
  metricLabels: [$("#metricOneLabel"), $("#metricTwoLabel"), $("#metricThreeLabel"), $("#metricFourLabel")],
  metricValues: [$("#metricTotal"), $("#metricOrganizations"), $("#metricIndividuals"), $("#metricArchived")]
};

document.querySelectorAll("[data-module]").forEach(button => button.addEventListener("click", () => switchModule(button.dataset.module)));
document.querySelector("#refreshBtn").addEventListener("click", loadRows);
els.newBtn.addEventListener("click", () => openForm());
[els.keyword, els.type, els.status, els.toggle].forEach(input => input.addEventListener("input", debounce(loadRows, 250)));
document.querySelectorAll(".tab").forEach(tab => tab.addEventListener("click", () => setTab(tab.dataset.tab)));
document.querySelectorAll("[data-close-dialog]").forEach(button => button.addEventListener("click", event => event.target.closest("dialog").close()));
els.form.addEventListener("submit", saveRecord);
els.contactForm.addEventListener("submit", addContact);

init();

async function init() {
  await loadLookups();
  await switchModule("clients");
}

async function loadLookups() {
  state.lookups.clients = await api("/api/clients?IncludeArchived=true");
  state.lookups.matters = await api("/api/matters");
}

async function switchModule(name) {
  state.module = name;
  state.selected = null;
  const config = modules[name];
  document.querySelectorAll("[data-module]").forEach(button => button.classList.toggle("active", button.dataset.module === name));
  els.title.textContent = config.title;
  els.eyebrow.textContent = `${config.title} workspace`;
  els.newBtn.textContent = config.newLabel;
  els.listTitle.textContent = config.listTitle;
  els.keyword.placeholder = config.keyword || "Filter is not used for this module";
  els.keyword.disabled = !config.keyword;
  els.typeLabel.textContent = config.typeLabel || "Type";
  els.toggleLabel.textContent = config.toggleLabel || "Include archived";
  els.metricLabels.forEach((label, index) => label.textContent = config.metrics[index]);
  fillSelect(els.status, ["", ...config.statusOptions], "All statuses");
  await prepareTypeFilter(config);
  els.keyword.value = "";
  els.status.value = "";
  els.type.value = "";
  els.toggle.checked = false;
  setTab("overview");
  await loadRows();
}

async function prepareTypeFilter(config) {
  els.type.disabled = false;
  if (config.typeOptions) {
    fillSelect(els.type, ["", ...config.typeOptions], "All types");
  } else if (state.module === "matters") {
    fillSelect(els.type, ["", ...state.lookups.clients.map(x => [x.id, x.displayName])], "All clients");
  } else if (["tasks", "deadlines", "documents"].includes(state.module)) {
    if (!state.lookups.matters.length) state.lookups.matters = await api("/api/matters");
    fillSelect(els.type, ["", ...state.lookups.matters.map(x => [x.id, x.title])], "All matters");
  } else {
    els.type.disabled = true;
  }
}

async function loadRows() {
  const config = modules[state.module];
  const query = new URLSearchParams();
  if (els.keyword.value.trim()) query.set("Keyword", els.keyword.value.trim());
  if (els.status.value) query.set("Status", els.status.value);
  if (state.module === "clients" && els.type.value) query.set("ClientType", els.type.value);
  if (state.module === "clients" && els.toggle.checked) query.set("IncludeArchived", "true");
  if (state.module === "matters" && els.type.value) query.set("ClientId", els.type.value);
  if (["tasks", "deadlines", "documents"].includes(state.module) && els.type.value) query.set("MatterId", els.type.value);
  if (state.module === "deadlines" && els.toggle.checked) query.set("CriticalOnly", "true");

  state.rows = await api(`${config.endpoint}?${query.toString()}`);
  renderRows();
  renderMetrics();
  if (state.rows.length) await selectRow(state.rows[0].id, false);
  else renderEmpty();
}

async function selectRow(id, rerender = true) {
  const config = modules[state.module];
  state.selected = await api(`${config.endpoint}/${id}`);
  if (rerender) renderRows();
  renderDetail();
}

function renderRows() {
  const config = modules[state.module];
  els.resultCount.textContent = `${state.rows.length} records`;
  els.list.innerHTML = state.rows.length ? "" : `<div class="empty-state"><strong>No records</strong><span>Create a record or adjust the filters.</span></div>`;
  state.rows.forEach(row => {
    const button = document.createElement("button");
    button.type = "button";
    button.className = `client-row ${state.selected?.id === row.id ? "active" : ""}`;
    button.innerHTML = `
      <div class="client-row-top">
        <span class="client-name">${h(config.name(row))}</span>
        <span class="badge ${badgeClass(row.status)}">${format(row.status)}</span>
      </div>
      <div class="client-meta"><span>${h(config.sub(row))}</span></div>
      <div class="client-meta"><span>${h(config.meta(row))}</span></div>
    `;
    button.addEventListener("click", () => selectRow(row.id));
    els.list.appendChild(button);
  });
}

function renderMetrics() {
  const values = modules[state.module].metricValues(state.rows);
  els.metricValues.forEach((el, index) => el.textContent = values[index] ?? 0);
}

function renderEmpty() {
  els.empty.classList.remove("hidden");
  els.detail.classList.add("hidden");
}

function renderDetail() {
  const config = modules[state.module];
  const item = state.selected;
  els.empty.classList.add("hidden");
  els.detail.classList.remove("hidden");
  els.detailCode.textContent = config.sub(item);
  els.detailName.textContent = config.name(item);
  els.detailActions.innerHTML = "";
  els.detailActions.appendChild(button("Edit", () => setTab("edit"), "secondary-button"));
  config.actions(item).forEach(([label, path, method, extra]) => els.detailActions.appendChild(button(label, () => runAction(path, method), `secondary-button ${extra || ""}`)));

  els.overview.innerHTML = `<div class="info-grid">${config.details(item).map(([label, value]) => info(label, value)).join("")}</div>`;
  renderEdit(config, item);
  renderContacts();
}

function renderEdit(config, item) {
  els.edit.innerHTML = `<form id="editRecordForm" class="form-grid">${formFields(config, item, true)}<div class="form-actions full"><button class="primary-button" type="submit">Save Changes</button></div></form>`;
  $("#editRecordForm").addEventListener("submit", async event => {
    event.preventDefault();
    await submitForm(new FormData(event.target), item.id);
  });
}

function renderContacts() {
  if (state.module !== "clients") {
    els.contacts.innerHTML = `<div class="empty-state"><strong>No contact panel</strong><span>Contacts are managed from client records.</span></div>`;
    return;
  }
  const contacts = state.selected.contacts || [];
  els.contacts.innerHTML = `
    <div class="panel-head" style="padding:0 0 14px;border-bottom:0">
      <h2>Contacts</h2>
      <button id="addContactBtn" class="primary-button" type="button">+ Add Contact</button>
    </div>
    <div class="contact-list">${contacts.length ? contacts.map(contactCard).join("") : `<div class="empty-state"><strong>No contacts</strong><span>Add the first related contact.</span></div>`}</div>
  `;
  $("#addContactBtn").addEventListener("click", () => { els.contactForm.reset(); els.contactDialog.showModal(); });
  document.querySelectorAll("[data-contact]").forEach(button => button.addEventListener("click", () => deactivateContact(button.dataset.contact)));
}

function openForm() {
  const config = modules[state.module];
  els.formTitle.textContent = config.newLabel.replace("+ ", "");
  els.formFields.innerHTML = `<div class="form-grid">${formFields(config, null, false)}</div>`;
  els.form.reset();
  els.dialog.showModal();
}

async function saveRecord(event) {
  event.preventDefault();
  await submitForm(new FormData(els.form), null);
  els.dialog.close();
}

async function submitForm(formData, id) {
  const config = modules[state.module];
  const data = Object.fromEntries([...formData.entries()].map(([key, value]) => [key, value === "" ? null : value]));
  data.isCritical = formData.get("isCritical") === "on";
  const payload = config.makePayload(data);
  delete payload.closedOn;
  if (id && state.module === "matters") payload.closedOn = data.closedOn;
  const saved = await api(id ? `${config.endpoint}/${id}` : config.endpoint, { method: id ? "PUT" : "POST", body: JSON.stringify(payload) });
  await loadLookups();
  await loadRows();
  await selectRow(saved.id);
  toast(id ? "Record updated" : "Record created");
}

async function runAction(path, method) {
  await api(path, { method });
  await loadLookups();
  await loadRows();
  toast("Status updated");
}

async function addContact(event) {
  event.preventDefault();
  const payload = Object.fromEntries(new FormData(els.contactForm).entries());
  await api(`/api/clients/${state.selected.id}/contacts`, { method: "POST", body: JSON.stringify(payload) });
  els.contactDialog.close();
  await selectRow(state.selected.id);
  setTab("contacts");
  toast("Contact added");
}

async function deactivateContact(id) {
  await api(`/api/clients/${state.selected.id}/contacts/${id}`, { method: "DELETE" });
  await selectRow(state.selected.id);
  setTab("contacts");
  toast("Contact deactivated");
}

function formFields(config, item, editing) {
  const values = config.values ? config.values(item || {}) : item || {};
  return config.fields
    .filter(field => editing || !field[5])
    .map(([name, label, type = "text", options, required]) => fieldHtml(name, label, type, options, required, values[name]))
    .join("");
}

function fieldHtml(name, label, type, options, required, value) {
  const req = required ? "required" : "";
  if (type === "textarea") return `<label class="full">${label}<textarea name="${name}" rows="3">${h(value || "")}</textarea></label>`;
  if (type === "checkbox") return `<label class="toggle"><input name="${name}" type="checkbox" ${value ? "checked" : ""}><span>${label}</span></label>`;
  if (type === "select") return `<label>${label}<select name="${name}" ${req}>${options.map(option => `<option value="${option}" ${value === option ? "selected" : ""}>${format(option)}</option>`).join("")}</select></label>`;
  if (type === "selectClients") return `<label>${label}<select name="${name}" ${req}>${state.lookups.clients.map(client => `<option value="${client.id}" ${Number(value) === client.id ? "selected" : ""}>${h(client.displayName)}</option>`).join("")}</select></label>`;
  if (type === "selectMatters") return `<label>${label}<select name="${name}" ${req}>${state.lookups.matters.map(matter => `<option value="${matter.id}" ${Number(value) === matter.id ? "selected" : ""}>${h(matter.title)}</option>`).join("")}</select></label>`;
  return `<label>${label}<input name="${name}" type="${type}" value="${h(value || "")}" ${req}></label>`;
}

async function api(path, options = {}) {
  const response = await fetch(path, { headers: { "Content-Type": "application/json" }, ...options });
  if (response.status === 204) return null;
  const body = (response.headers.get("content-type") || "").includes("application/json") ? await response.json() : await response.text();
  if (!response.ok) throw new Error(body?.message || body?.Message || body?.title || body || "Request failed");
  return body;
}

function fillSelect(select, options, emptyLabel) {
  select.innerHTML = options.map(option => {
    if (option === "") return `<option value="">${emptyLabel}</option>`;
    if (Array.isArray(option)) return `<option value="${option[0]}">${h(option[1])}</option>`;
    return `<option value="${option}">${format(option)}</option>`;
  }).join("");
}

function setTab(tabName) {
  document.querySelectorAll(".tab").forEach(tab => tab.classList.toggle("active", tab.dataset.tab === tabName));
  els.overview.classList.toggle("hidden", tabName !== "overview");
  els.contacts.classList.toggle("hidden", tabName !== "contacts");
  els.edit.classList.toggle("hidden", tabName !== "edit");
}

function button(label, onClick, className) {
  const el = document.createElement("button");
  el.type = "button";
  el.className = className;
  el.textContent = label;
  el.addEventListener("click", onClick);
  return el;
}

function contactCard(contact) {
  return `<article class="contact-card ${contact.isActive ? "" : "inactive"}">
    <div class="contact-card-head"><div><strong>${h(contact.name)}</strong><div class="client-meta"><span>${h(contact.relationshipType)}</span><span>${h(contact.company || "No company")}</span></div></div><span class="badge ${contact.isActive ? "active" : "archived"}">${contact.isActive ? "Active" : "Inactive"}</span></div>
    <div class="client-meta" style="margin-top:10px"><span>${h(contact.email || "No email")}</span><span>${h(contact.phone || "No phone")}</span></div>
    ${contact.notes ? `<p style="margin:10px 0 0;color:var(--muted)">${h(contact.notes)}</p>` : ""}
    ${contact.isActive ? `<div class="form-actions"><button class="secondary-button danger-button" type="button" data-contact="${contact.id}">Deactivate</button></div>` : ""}
  </article>`;
}

function info(label, value) {
  return `<div class="info-item"><span>${h(label)}</span><strong>${h(value || "Not provided")}</strong></div>`;
}

function formatAddress(address) {
  if (!address) return "";
  return [address.addressLine1, address.addressLine2, address.city, address.state, address.postcode, address.country].filter(Boolean).join(", ");
}

function badgeClass(status) {
  if (["Archived", "Missed", "Cancelled"].includes(status)) return "archived";
  if (["OnHold", "DueSoon", "Urgent", "Review"].includes(status)) return "hold";
  if (["ActiveClient", "Open", "Completed", "Met", "Final", "Filed"].includes(status)) return "active";
  return "";
}

function format(value) {
  return String(value || "").replace(/([a-z])([A-Z])/g, "$1 $2");
}

function toast(message) {
  els.toast.textContent = message;
  els.toast.classList.remove("hidden");
  clearTimeout(toast.timer);
  toast.timer = setTimeout(() => els.toast.classList.add("hidden"), 3000);
}

function debounce(fn, delay) {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => fn(...args), delay);
  };
}

function h(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}
