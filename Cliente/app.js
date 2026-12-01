"use strict";
// Cliente Ajax sin dependencias externas. El token se conserva solo en memoria.
const state = {
  token: "",
  connected: false,
  busy: false,
  tasks: [],
  editingId: null,
  deletingId: null
};
const $ = id => document.getElementById(id);
class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

function notify(text, error = false) {
  $("message").hidden = false;
  $("message").textContent = text;
  $("message").setAttribute("role", error ? "alert" : "status");
  $("message").setAttribute("aria-live", error ? "assertive" : "polite");
  $("message").classList.toggle("error", error);
}

function clearMessage() {
  $("message").hidden = true;
}

function controls() {
  $("taskFields").disabled = !state.connected || state.busy;
  for (const id of ["refreshButton", "search", "filter"]) $(id).disabled = !state.connected || state.busy;
  $("connectButton").disabled = state.busy;
  $("connectButton").textContent = state.busy && !state.connected ? "Conectando…" : "Conectar";
  $("token").disabled = state.busy;
  $("disconnectButton").disabled = !state.connected || state.busy;
  $("saveButton").textContent = state.busy ? "Espere…" : state.editingId === null ? "Crear tarea" : "Guardar cambios";
  $("connectionStatus").textContent = state.busy ? "Procesando…" : state.connected ? "API conectada" : "Sin conexión";
  $("connectionStatus").classList.toggle("disconnected", !state.connected);
}
async function request(path = "", options = {}) {
  const abort = new AbortController();
  const timer = setTimeout(() => abort.abort(), 12000);
  try {
    const response = await fetch("/api/tasks" + path, {
      ...options,
      headers: {
        "X-Api-Token": state.token,
        ...(options.body ? {
          "Content-Type": "application/json"
        } : {}),
        ...options.headers
      },
      cache: "no-store",
      signal: abort.signal
    });
    const data = response.status === 204 ? null : await response.json().catch(() => null);
    if (!response.ok) {
      let message = data?.detail || data?.title || "No fue posible completar la solicitud.";
      if (data?.errors) message += "\n" + [...new Set(Object.values(data.errors).flat())].join("\n");
      throw new ApiError(message, response.status);
    }
    return data;
  } catch (error) {
    if (error instanceof ApiError) throw error;
    throw new ApiError(error.name === "AbortError" ? "La API tardó demasiado en responder. Intente nuevamente." : "No se pudo conectar con la API. Compruebe que la aplicación esté ejecutándose.", 0);
  } finally {
    clearTimeout(timer);
  }
}

function handleError(error) {
  if (error.status === 401) {
    state.token = "";
    state.connected = false;
    state.tasks = [];
    state.deletingId = null;
    if ($("deleteDialog").open) $("deleteDialog").close();
    resetForm();
    render();
  }
  notify(error.message, true);
}

function resetForm() {
  state.editingId = null;
  $("taskForm").reset();
  updateCharacterCounts();
  $("editorMode").textContent = "NUEVA TAREA";
  $("formTitle").textContent = "¿Qué necesita hacer?";
  $("saveButton").textContent = "Crear tarea";
  $("cancelButton").hidden = true;
}

function updateCharacterCounts() {
  $("titleCount").textContent = `${$("title").value.length} / 120`;
  $("descriptionCount").textContent = `${$("description").value.length} / 2000`;
}

function render() {
  $("total").textContent = state.tasks.length;
  $("pending").textContent = state.tasks.filter(t => !t.isCompleted).length;
  $("completed").textContent = state.tasks.filter(t => t.isCompleted).length;
  const term = $("search").value.trim().toLocaleLowerCase();
  const filter = $("filter").value;
  const tasks = state.tasks.filter(t => (filter === "all" || (filter === "completed") === t.isCompleted) && (t.title + " " + t.description).toLocaleLowerCase().includes(term));
  $("resultsCount").textContent = state.connected ? `Mostrando ${tasks.length} de ${state.tasks.length} ${state.tasks.length === 1 ? "tarea" : "tareas"}.` : "";
  $("taskRows").replaceChildren();
  $("tasksTable").hidden = tasks.length === 0;
  $("empty").hidden = tasks.length !== 0;
  $("empty").textContent = !state.connected ? "Conecte con la API para consultar sus tareas." : state.tasks.length === 0 ? "No hay tareas todavía. Cree su primera tarea." : "No hay tareas que coincidan con el filtro.";
  const rows = document.createDocumentFragment();
  for (const task of tasks) {
    const row = document.createElement("tr");
    row.dataset.id = task.id;
    const info = document.createElement("td");
    const title = document.createElement("strong");
    title.className = "task-title";
    title.textContent = task.title;
    const description = document.createElement("span");
    description.className = "task-description";
    description.textContent = task.description || "Sin descripción";
    info.append(title, description);
    const status = document.createElement("td");
    const badge = document.createElement("span");
    badge.className = "status" + (task.isCompleted ? " done" : "");
    badge.textContent = task.isCompleted ? "Completada" : "Pendiente";
    status.append(badge);
    const actions = document.createElement("td");
    const group = document.createElement("div");
    group.className = "row-actions";
    for (const [action, label, style] of [
        ["edit", "Editar", "secondary"],
        ["status", task.isCompleted ? "Marcar pendiente" : "Completar", "secondary"],
        ["delete", "Eliminar", "danger"]
      ]) {
      const b = document.createElement("button");
      b.type = "button";
      b.textContent = label;
      b.className = style;
      b.dataset.action = action;
      b.disabled = state.busy || state.editingId !== null;
      group.append(b);
    }
    actions.append(group);
    row.append(info, status, actions);
    rows.append(row);
  }
  $("taskRows").append(rows);
  controls();
}
async function loadTasks() {
  state.tasks = await request();
  state.connected = true;
  render();
}
async function run(action) {
  if (state.busy) return;
  state.busy = true;
  render();
  try {
    await action();
  } catch (error) {
    handleError(error);
  } finally {
    state.busy = false;
    render();
  }
}
$("connectForm").addEventListener("submit", event => {
  event.preventDefault();
  clearMessage();
  state.token = $("token").value.trim();
  run(async () => {
    await loadTasks();
    $("token").value = "";
    notify("Conexión establecida. Ya puede gestionar sus tareas.");
  });
});
$("disconnectButton").addEventListener("click", () => {
  state.token = "";
  state.connected = false;
  state.tasks = [];
  $("token").value = "";
  resetForm();
  clearMessage();
  render();
});
$("refreshButton").addEventListener("click", () => run(async () => {
  await loadTasks();
  notify("Lista actualizada correctamente.");
}));
$("taskForm").addEventListener("submit", event => {
  event.preventDefault();
  const title = $("title").value.trim();
  const description = $("description").value.trim();
  if (!title) {
    notify("El título es obligatorio y no puede contener solo espacios.", true);
    $("title").focus();
    return;
  }
  if (title.length > 120 || description.length > 2000) {
    notify("Revise las longitudes del título y la descripción.", true);
    return;
  }
  const id = state.editingId;
  const payload = {
    title,
    description,
    isCompleted: $("isCompleted").checked
  };
  run(async () => {
    await request(id === null ? "" : "/" + id, {
      method: id === null ? "POST" : "PUT",
      body: JSON.stringify(payload)
    });
    resetForm();
    await loadTasks();
    notify(id === null ? "Tarea creada correctamente." : "Tarea actualizada correctamente.");
  });
});
$("cancelButton").addEventListener("click", () => {
  resetForm();
  clearMessage();
  render();
});
$("taskRows").addEventListener("click", event => {
  const b = event.target.closest("button[data-action]");
  if (!b || state.busy) return;
  const id = Number(b.closest("tr").dataset.id);
  const task = state.tasks.find(t => t.id === id);
  if (!task) return;
  if (b.dataset.action === "edit") {
    state.editingId = id;
    $("title").value = task.title;
    $("description").value = task.description;
    $("isCompleted").checked = task.isCompleted;
    $("editorMode").textContent = "EDITAR TAREA";
    $("formTitle").textContent = "Actualizar información";
    $("saveButton").textContent = "Guardar cambios";
    $("cancelButton").hidden = false;
    clearMessage();
    updateCharacterCounts();
    render();
    $("title").focus();
  }
  if (b.dataset.action === "status") run(async () => {
    await request("/" + id + "/status", {
      method: "PATCH",
      body: JSON.stringify({
        isCompleted: !task.isCompleted
      })
    });
    await loadTasks();
    notify("Estado actualizado correctamente.");
  });
  if (b.dataset.action === "delete") {
    state.deletingId = id;
    $("deleteTitle").textContent = task.title;
    $("deleteDialog").showModal();
  }
});
$("cancelDelete").addEventListener("click", () => {
  $("deleteDialog").close();
  state.deletingId = null;
});
$("deleteDialog").addEventListener("close", () => {
  state.deletingId = null;
});
$("confirmDelete").addEventListener("click", () => {
  const id = state.deletingId;
  $("deleteDialog").close();
  state.deletingId = null;
  if (id === null) return;
  run(async () => {
    await request("/" + id, {
      method: "DELETE"
    });
    await loadTasks();
    notify("Tarea eliminada correctamente.");
  });
});
for (const id of ["search", "filter"]) $(id).addEventListener("input", render);
for (const id of ["title", "description"]) $(id).addEventListener("input", updateCharacterCounts);
updateCharacterCounts();
render();
