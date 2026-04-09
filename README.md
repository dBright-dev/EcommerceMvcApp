
## EcommerceMvcApp 🛍️
A lightweight, modern web application converted from a C# Console Application to ASP.NET Core MVC. This project serves as a functional demonstration of migrating console-based business logic to a multi-tier web architecture. [1] 
## 🚀 Features

* Product Catalog: View a dynamic list of tech products with South African Rand (ZAR) currency formatting.
* Persistent Store Service: Uses a singleton service to maintain state (products and cart) while the application is running.
* Shopping Cart: Add items, update quantities automatically, and view real-time total price calculations.
* Mock Checkout: Simulated checkout process that clears the current session cart.
* MVC Architecture: Clean separation of Models (Data), Views (UI), and Controllers (Logic). [2] 

## 🛠️ Tech Stack

* Framework: ASP.NET Core MVC
* Language: C#
* UI: HTML5, CSS3, Bootstrap 5 (Standard MVC Template)
* Pattern: Singleton Dependency Injection for state management. [3, 4] 

## 📂 Project Structure

EcommerceMvcApp/
├── Controllers/
│   └── HomeController.cs    # Handles navigation and cart logic
├── Models/
│   └── EcommerceModels.cs # Product, CartItem, and ViewModels
├── Services/
│   └── StoreService.cs     # Mock data repository and cart storage
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml    # Product List View
│   │   ├── Cart.cshtml     # Shopping Cart View
│   │   └── Checkout.cshtml # Success Confirmation View
│   └── Shared/             # Layout and global styling
└── Program.cs              # Service registration and app configuration

## ⚙️ Getting Started## Prerequisites

* .NET 6.0 SDK or higher.
* Visual Studio 2022 or VS Code.

## Installation & Setup

   1. Clone the project or copy the source files into a new MVC template.
   2. Register the Service: Ensure StoreService is registered in Program.cs:
   
   builder.Services.AddSingleton<StoreService>();
   
   3. Restore Packages:
   
   dotnet restore
   
   4. Run the App:
   
   dotnet run
   
   Access the app at https://localhost:7xxx (as shown in your terminal).

## 📝 Usage

   1. Browse: Click "Add to Cart" next to any product on the home page.
   2. View: Navigate to the "Cart" to see your items and the grand total in ZAR.
   3. Order: Click "Place Order" to finish your shopping session.

