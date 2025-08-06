use std::os::raw::{c_char, c_int};
use std::ffi::{CStr, CString};
use tokio::io::{AsyncReadExt, AsyncWriteExt};
use tokio::net::{TcpStream, TcpListener};
use tokio::runtime::Runtime;

// Global runtime - Edition 2024 syntax improvements
lazy_static::lazy_static! {
    static ref RT: Runtime = Runtime::new().unwrap();
}

// Simple message structure with Edition 2024 features
#[derive(Debug)]
struct Message {
    data: String,
}

impl Message {
    fn to_bytes(&self) -> Vec<u8> {
        self.data.as_bytes().to_vec()
    }
    
    fn from_bytes(bytes: &[u8]) -> Self {
        Self {
            data: String::from_utf8_lossy(bytes).to_string(),
        }
    }
}

// TCP Client with improved error handling (Edition 2024)
pub struct SimpleClient {
    stream: Option<TcpStream>,
}

impl SimpleClient {
    pub fn new() -> Self {
        Self { stream: None }
    }
    
    pub async fn connect(&mut self, addr: &str) -> Result<(), Box<dyn std::error::Error>> {
        let stream = TcpStream::connect(addr).await?;
        self.stream = Some(stream);
        Ok(())
    }
    
    pub async fn send(&mut self, text: &str) -> Result<(), Box<dyn std::error::Error>> {
        if let Some(stream) = &mut self.stream {
            let msg = Message { data: text.to_string() };
            let bytes = msg.to_bytes();
            let len = bytes.len() as u32;
            
            stream.write_u32(len).await?;
            stream.write_all(&bytes).await?;
            Ok(())
        } else {
            Err("Not connected".into())
        }
    }
    
    pub async fn receive(&mut self) -> Result<String, Box<dyn std::error::Error>> {
        if let Some(stream) = &mut self.stream {
            let len = stream.read_u32().await?;
            let mut buf = vec![0u8; len as usize];
            stream.read_exact(&mut buf).await?;
            
            let msg = Message::from_bytes(&buf);
            Ok(msg.data)
        } else {
            Err("Not connected".into())
        }
    }
}

// TCP Server with Edition 2024 async improvements
pub async fn run_server(addr: &str) -> Result<(), Box<dyn std::error::Error>> {
    let listener = TcpListener::bind(addr).await?;
    println!("Server listening on {addr}");
    
    loop {
        let (mut stream, addr) = listener.accept().await?;
        println!("New connection from: {addr}");
        
        tokio::spawn(async move {
            let mut buf = vec![0u8; 1024];
            
            loop {
                let len = match stream.read_u32().await {
                    Ok(len) => len,
                    Err(_) => {
                        println!("Client {addr} disconnected");
                        break;
                    }
                };
                
                if len > 1024 { 
                    println!("Message too large from {addr}");
                    break; 
                }
                
                buf.resize(len as usize, 0);
                if stream.read_exact(&mut buf).await.is_err() { 
                    println!("Read error from {addr}");
                    break; 
                }
                
                let msg = Message::from_bytes(&buf);
                println!("Server received from {addr}: {}", msg.data);
                
                // Echo back with Edition 2024 string formatting
                let response = format!("Echo from server: {}", msg.data);
                let response_bytes = response.as_bytes();
                let response_len = response_bytes.len() as u32;
                
                if stream.write_u32(response_len).await.is_ok() {
                    let _ = stream.write_all(response_bytes).await;
                }
            }
        });
    }
}

// FFI for Unity with improved safety (Edition 2024)
static mut CLIENT: Option<SimpleClient> = None;

#[no_mangle]
pub extern "C" fn tcp_create() -> c_int {
    unsafe {
        CLIENT = Some(SimpleClient::new());
    }
    0
}

#[no_mangle]
pub extern "C" fn tcp_connect(addr: *const c_char) -> c_int {
    let addr_str = unsafe {
        if addr.is_null() {
            return -1;
        }
        match CStr::from_ptr(addr).to_str() {
            Ok(s) => s,
            Err(_) => return -1,
        }
    };
    
    RT.block_on(async {
        unsafe {
            if let Some(client) = &mut CLIENT {
                match client.connect(addr_str).await {
                    Ok(_) => 0,
                    Err(_) => -3,
                }
            } else {
                -4
            }
        }
    })
}

#[no_mangle]
pub extern "C" fn tcp_send(text: *const c_char) -> c_int {
    let text_str = unsafe {
        if text.is_null() {
            return -1;
        }
        match CStr::from_ptr(text).to_str() {
            Ok(s) => s,
            Err(_) => return -1,
        }
    };
    
    RT.block_on(async {
        unsafe {
            if let Some(client) = &mut CLIENT {
                match client.send(text_str).await {
                    Ok(_) => 0,
                    Err(_) => -3,
                }
            } else {
                -4
            }
        }
    })
}

#[no_mangle]
pub extern "C" fn tcp_receive() -> *mut c_char {
    RT.block_on(async {
        unsafe {
            if let Some(client) = &mut CLIENT {
                match client.receive().await {
                    Ok(text) => {
                        match CString::new(text) {
                            Ok(c_string) => c_string.into_raw(),
                            Err(_) => std::ptr::null_mut(),
                        }
                    },
                    Err(_) => std::ptr::null_mut(),
                }
            } else {
                std::ptr::null_mut()
            }
        }
    })
}

#[no_mangle]
pub extern "C" fn tcp_free_string(ptr: *mut c_char) {
    if !ptr.is_null() {
        unsafe {
            let _ = CString::from_raw(ptr);
        }
    }
}