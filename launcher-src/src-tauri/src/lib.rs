use serde::{Deserialize, Serialize};
use std::net::{TcpStream, ToSocketAddrs};
use std::path::{Path, PathBuf};
use std::time::Duration;
use tauri::Manager;

#[derive(Serialize, Deserialize, Clone)]
pub struct ServerEntry {
    pub name: String,
    pub host: String,
    pub port: u16,
}

#[derive(Serialize, Deserialize, Clone)]
pub struct Settings {
    pub client_path: String,
    pub servers: Vec<ServerEntry>,
    pub selected_server: usize,
    pub width: u32,
    pub height: u32,
    pub windowed: bool,
}

impl Default for Settings {
    fn default() -> Self {
        Self {
            client_path: r"C:\Users\felip\Desktop\MuLipex\client-game\Main.exe".into(),
            servers: vec![ServerEntry {
                name: "MuLipex (local)".into(),
                host: "127.127.127.127".into(),
                port: 44406,
            }],
            selected_server: 0,
            width: 1280,
            height: 720,
            windowed: true,
        }
    }
}

fn settings_path(app: &tauri::AppHandle) -> Result<PathBuf, String> {
    let dir = app
        .path()
        .app_config_dir()
        .map_err(|e| format!("Sem diretório de configuração: {e}"))?;
    std::fs::create_dir_all(&dir).map_err(|e| e.to_string())?;
    Ok(dir.join("settings.json"))
}

#[tauri::command]
fn load_settings(app: tauri::AppHandle) -> Settings {
    settings_path(&app)
        .ok()
        .and_then(|p| std::fs::read_to_string(p).ok())
        .and_then(|json| serde_json::from_str(&json).ok())
        .unwrap_or_default()
}

#[tauri::command]
fn save_settings(app: tauri::AppHandle, settings: Settings) -> Result<(), String> {
    let path = settings_path(&app)?;
    let json = serde_json::to_string_pretty(&settings).map_err(|e| e.to_string())?;
    std::fs::write(path, json).map_err(|e| e.to_string())
}

/// Testa se o servidor responde na porta (timeout de 1,5s).
#[tauri::command]
fn check_server(host: String, port: u16) -> bool {
    let Ok(addrs) = (host.as_str(), port).to_socket_addrs() else {
        return false;
    };
    for addr in addrs {
        if TcpStream::connect_timeout(&addr, Duration::from_millis(1500)).is_ok() {
            return true;
        }
    }
    false
}

/// Grava a resolução escolhida no config.ini do cliente, preservando as outras seções.
fn write_client_config(client_dir: &Path, settings: &Settings) -> Result<(), String> {
    let ini_path = client_dir.join("config.ini");
    let mut conf = ini::Ini::load_from_file(&ini_path).unwrap_or_default();
    conf.with_section(Some("Window"))
        .set("Width", settings.width.to_string())
        .set("Height", settings.height.to_string())
        .set("Windowed", if settings.windowed { "1" } else { "0" });
    conf.write_to_file(&ini_path).map_err(|e| e.to_string())
}

#[tauri::command]
fn launch_client(app: tauri::AppHandle, settings: Settings) -> Result<(), String> {
    let server = settings
        .servers
        .get(settings.selected_server)
        .ok_or("Nenhum servidor selecionado")?;

    let exe = PathBuf::from(&settings.client_path);
    if !exe.is_file() {
        return Err(format!("Main.exe não encontrado em: {}", exe.display()));
    }
    let client_dir = exe.parent().ok_or("Caminho do cliente inválido")?;

    write_client_config(client_dir, &settings)?;

    std::process::Command::new(&exe)
        .current_dir(client_dir)
        .args([
            "connect".to_string(),
            format!("/u{}", server.host),
            format!("/p{}", server.port),
        ])
        .spawn()
        .map_err(|e| format!("Falha ao iniciar o cliente: {e}"))?;

    save_settings(app, settings)
}

#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    tauri::Builder::default()
        .plugin(tauri_plugin_opener::init())
        .invoke_handler(tauri::generate_handler![
            load_settings,
            save_settings,
            check_server,
            launch_client
        ])
        .run(tauri::generate_context!())
        .expect("error while running tauri application");
}
