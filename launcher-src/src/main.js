const { invoke } = window.__TAURI__.core;

let settings;

const el = (id) => document.getElementById(id);

function currentSettings() {
  const [width, height] = el("resolution-select").value.split("x").map(Number);
  return {
    ...settings,
    selected_server: Number(el("server-select").value),
    width,
    height,
    windowed: el("windowed-check").checked,
    client_path: el("client-path").value.trim(),
  };
}

function fillForm() {
  const select = el("server-select");
  select.innerHTML = "";
  settings.servers.forEach((s, i) => {
    const opt = document.createElement("option");
    opt.value = i;
    opt.textContent = `${s.name} — ${s.host}:${s.port}`;
    select.appendChild(opt);
  });
  select.value = settings.selected_server;

  const res = `${settings.width}x${settings.height}`;
  const resSelect = el("resolution-select");
  if ([...resSelect.options].some((o) => o.value === res)) {
    resSelect.value = res;
  }
  el("windowed-check").checked = settings.windowed;
  el("client-path").value = settings.client_path;
}

async function refreshStatus() {
  const dot = el("server-status");
  const server = settings.servers[Number(el("server-select").value)];
  if (!server) return;
  dot.className = "status";
  const online = await invoke("check_server", {
    host: server.host,
    port: server.port,
  });
  dot.className = `status ${online ? "online" : "offline"}`;
  dot.title = online ? "Servidor online" : "Servidor offline";
}

async function play() {
  const btn = el("play-btn");
  const msg = el("message");
  btn.disabled = true;
  msg.className = "message";
  msg.textContent = "Iniciando o cliente...";
  try {
    settings = currentSettings();
    await invoke("launch_client", { settings });
    msg.textContent = "Bom jogo! ⚔";
    setTimeout(() => (msg.textContent = ""), 4000);
  } catch (err) {
    msg.className = "message error";
    msg.textContent = String(err);
  } finally {
    btn.disabled = false;
  }
}

window.addEventListener("DOMContentLoaded", async () => {
  settings = await invoke("load_settings");
  fillForm();
  refreshStatus();
  setInterval(refreshStatus, 10000);

  el("server-select").addEventListener("change", refreshStatus);
  el("play-btn").addEventListener("click", play);
});
