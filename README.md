# ShopBuddy E-commerce Platform

A full-featured e-commerce web application built with C# and ASP.NET Core, featuring product catalog, shopping cart, and order management.

## 🚀 Features

### Core E-commerce Features

- **Product Management**: Browse products by category, search functionality, and detailed product views
- **Shopping Cart**: Add/remove items, update quantities, and view cart totals
- **User Accounts**: User registration and authentication system
- **Order Tracking**: Complete order management and tracking
- **Responsive Design**: Mobile-friendly interface built with Bootstrap

### Technical Features

- **MVC Architecture**: Clean separation of concerns
- **Entity Framework Core**: Data access with code-first approach
- **In-Memory Database**: Development-friendly database for testing
- **Session Management**: Shopping cart persistence across sessions
- **Validation**: Client and server-side data validation

## 🛠️ Technologies Used

- **Backend**: C#, ASP.NET Core 9.0
- **Framework**: ASP.NET Core MVC
- **Database**: Entity Framework Core with In-Memory Database
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap 5
- **Icons**: Bootstrap Icons
- **Development**: .NET 9.0 SDK

## 📋 Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022, VS Code, or any .NET-compatible IDE
- Git for version control

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd shopbuddy-ecommerce
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
dotnet run
```

### 4. Access the Application

Open your browser and navigate to:

```
https://localhost:7001
http://localhost:5000
```

## 🏗️ Project Structure

```
ShopBuddy/
├── Controllers/          # MVC Controllers
│   ├── CartController.cs
│   ├── HomeController.cs
│   └── ProductsController.cs
├── Data/                 # Data Access Layer
│   └── ShopBuddyContext.cs
├── Models/               # Data Models
│   ├── Product.cs
│   ├── User.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── CartItem.cs
│   └── ViewModels/
│       ├── ProductViewModel.cs
│       └── CartViewModel.cs
├── Views/                # Razor Views
│   ├── Cart/
│   ├── Home/
│   ├── Products/
│   └── Shared/
├── wwwroot/             # Static Files
│   ├── css/
│   ├── js/
│   └── lib/
└── Program.cs           # Application Entry Point
```

## 🎯 Key Features Explained

### Product Catalog

- **Grid Layout**: Responsive product grid with search and filtering
- **Category Filtering**: Browse products by category
- **Search Functionality**: Find products by name or description
- **Pagination**: Navigate through large product catalogs

### Shopping Cart

- **Session-Based**: Cart persists across browser sessions
- **Quantity Management**: Update item quantities dynamically
- **Real-time Calculations**: Automatic tax and shipping calculations
- **Free Shipping**: Free shipping on orders over $50

### User Experience

- **Responsive Design**: Works seamlessly on all devices
- **Modern UI**: Clean, professional interface with Bootstrap
- **Interactive Elements**: Hover effects and smooth transitions
- **Intuitive Navigation**: Easy-to-use navigation and breadcrumbs

## 🔧 Configuration

### Database

The application uses Entity Framework Core with an in-memory database for development. To switch to a production database:

1. Update the connection string in `appsettings.json`
2. Change the database provider in `Program.cs`
3. Run Entity Framework migrations

### Session Configuration

Session timeout is set to 30 minutes by default. You can modify this in `Program.cs`:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // ... other options
});
```

## 📱 Responsive Design

The application is built with mobile-first responsive design principles:

- Bootstrap 5 grid system
- Responsive navigation
- Mobile-optimized product cards
- Touch-friendly buttons and controls

## 🚀 Deployment

### Local Development

```bash
dotnet run
```

### Production Build

```bash
dotnet publish -c Release
```

### Docker Support

```bash
docker build -t shopbuddy .
docker run -p 8080:80 shopbuddy
```

## 🔒 Security Features

- Input validation and sanitization
- CSRF protection
- Secure session management
- SQL injection prevention through Entity Framework

## 📊 Performance Features

- In-memory database for fast development
- Optimized database queries
- Efficient pagination
- Minimal JavaScript for fast loading

## 🧪 Testing

The application includes:

- Unit test project structure
- Integration test setup
- Mock data for development

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:

- Create an issue in the repository
- Check the documentation
- Review the code examples

## 🔮 Future Enhancements

- Payment gateway integration
- User authentication and authorization
- Admin panel for product management
- Order processing and fulfillment
- Email notifications
- Advanced search and filtering
- Product reviews and ratings
- Wishlist functionality
- Multi-language support

## 📈 Performance Metrics

- Fast page load times
- Efficient database queries
- Optimized image handling
- Minimal bundle sizes

---

**Built with ❤️ using ASP.NET Core and Bootstrap**
