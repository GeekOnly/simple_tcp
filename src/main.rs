use simple_tcp::{SimpleClient, run_server};

#[tokio::main]
async fn main() {
    let args: Vec<String> = std::env::args().collect();
    
    if args.len() > 1 && args[1] == "server" {
        // Run server
        println!("Starting server...");
        if let Err(e) = run_server("127.0.0.1:7777").await {
            println!("Server error: {}", e);
        }
    } else {
        // Run client test
        println!("Testing client...");
        let mut client = SimpleClient::new();
        
        // Connect
        if let Err(e) = client.connect("127.0.0.1:7777").await {
            println!("Connect failed: {}", e);
            return;
        }
        println!("Connected!");
        
        // Send message
        if let Err(e) = client.send("Hello from Client Rust!").await {
            println!("Send failed: {}", e);
            return;
        }
        println!("Sent message");
        
        // Receive response
        match client.receive().await {
            Ok(response) => println!("Received: {}", response),
            Err(e) => println!("Receive failed: {}", e),
        }
    }
}