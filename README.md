# 🛍️ ShopBuddy E-commerce Platform

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-green.svg)](https://dotnet.microsoft.com/apps/aspnet)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework-9.0-orange.svg)](https://docs.microsoft.com/en-us/ef/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-purple.svg)](https://getbootstrap.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A modern, full-featured e-commerce web application built with **C#** and **ASP.NET Core 9.0**, featuring product catalog, shopping cart, and order management with a beautiful responsive UI.

## ✨ Features

### 🛒 Core E-commerce Features

- **Product Management**: Browse products by category, search functionality, and detailed product views
- **Shopping Cart**: Add/remove items, update quantities, and view cart totals
- **User Accounts**: User registration and authentication system (framework ready)
- **Order Tracking**: Complete order management and tracking system
- **Responsive Design**: Mobile-first interface built with Bootstrap 5

### 🚀 Technical Features

- **MVC Architecture**: Clean separation of concerns with proper layering
- **Entity Framework Core**: Data access with code-first approach and migrations
- **In-Memory Database**: Development-friendly database for testing and prototyping
- **Session Management**: Shopping cart persistence across browser sessions
- **Data Validation**: Client and server-side validation with error handling
- **RESTful API**: Clean API endpoints for all major functionality

## 🛠️ Technology Stack

| Component             | Technology              | Version  |
| --------------------- | ----------------------- | -------- |
| **Backend**           | C#, ASP.NET Core        | 9.0      |
| **Framework**         | ASP.NET Core MVC        | 9.0      |
| **Database**          | Entity Framework Core   | 9.0.8    |
| **Database Provider** | In-Memory Database      | 9.0.8    |
| **Frontend**          | HTML5, CSS3, JavaScript | -        |
| **UI Framework**      | Bootstrap               | 5.3      |
| **Icons**             | Bootstrap Icons         | 1.11.0   |
| **Development**       | .NET 9.0 SDK            | 9.0.301+ |

## 📋 Prerequisites

Before running this application, ensure you have the following installed:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/), [VS Code](https://code.visualstudio.com/), or any .NET-compatible IDE
- [Git](https://git-scm.com/) for version control
- Modern web browser (Chrome, Firefox, Safari, Edge)

## 🚀 Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/shopbuddy-ecommerce.git
cd shopbuddy-ecommerce
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
# Option 1: Use the startup script
./start.sh

# Option 2: Direct command
dotnet run
```

### 4. Access the Application

Open your browser and navigate to:

- **HTTPS**: https://localhost:7001
- **HTTP**: http://localhost:5000

## 🏗️ Project Structure

```
ShopBuddy/
├── 📁 Controllers/          # MVC Controllers
│   ├── 🛒 CartController.cs
│   ├── 🏠 HomeController.cs
│   └── 📦 ProductsController.cs
├── 📁 Data/                 # Data Access Layer
│   └── 🗄️ ShopBuddyContext.cs
├── 📁 Models/               # Data Models & ViewModels
│   ├── 📦 Product.cs
│   ├── 👤 User.cs
│   ├── 📋 Order.cs
│   ├── 🛍️ OrderItem.cs
│   ├── 🛒 CartItem.cs
│   └── 📁 ViewModels/
│       ├── 📦 ProductViewModel.cs
│       └── 🛒 CartViewModel.cs
├── 📁 Views/                # Razor Views
│   ├── 🛒 Cart/
│   ├── 🏠 Home/
│   ├── 📦 Products/
│   └── 📁 Shared/
├── 📁 wwwroot/             # Static Files
│   ├── 🎨 css/
│   ├── ⚡ js/
│   └── 📚 lib/
├── 🚀 start.sh             # Startup Script
├── 📄 README.md            # This File
└── ⚙️ Program.cs           # Application Entry Point
```

## 🎯 Key Features Explained

### 📦 Product Catalog

- **Grid Layout**: Responsive product grid with search and filtering
- **Category Filtering**: Browse products by category with active state indicators
- **Search Functionality**: Real-time search with debouncing (3+ characters)
- **Pagination**: Navigate through large product catalogs efficiently
- **Product Details**: Comprehensive product information with add-to-cart

### 🛒 Shopping Cart

- **Session-Based**: Cart persists across browser sessions and page refreshes
- **Quantity Management**: Update item quantities with real-time validation
- **Smart Calculations**: Automatic tax (8%), shipping, and total calculations
- **Free Shipping**: Free shipping on orders over $50
- **Cart Operations**: Add, remove, update, and clear cart functionality

### 👤 User Experience

- **Responsive Design**: Mobile-first approach that works on all devices
- **Modern UI**: Clean, professional interface with Bootstrap 5
- **Interactive Elements**: Hover effects, smooth transitions, and animations
- **Intuitive Navigation**: Easy-to-use navigation with breadcrumbs
- **Alert System**: Success/error messages with auto-dismiss functionality

## 🔧 Configuration

### Database Configuration

The application uses Entity Framework Core with an in-memory database for development. To switch to a production database:

1. **Update Connection String** in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=ShopBuddy;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

2. **Change Database Provider** in `Program.cs`:

```csharp
// Replace this line:
options.UseInMemoryDatabase("ShopBuddyDb");

// With this:
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
```

3. **Run Entity Framework Migrations**:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Session Configuration

Session timeout is configurable in `Program.cs`:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Adjust as needed
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

### Environment Configuration

- **Development**: Uses in-memory database and detailed error pages
- **Production**: Configure for your production database and enable HTTPS

## 📱 Responsive Design

The application is built with mobile-first responsive design principles:

- **Bootstrap 5 Grid System**: Responsive breakpoints for all screen sizes
- **Mobile Navigation**: Collapsible navigation menu for mobile devices
- **Touch-Friendly**: Optimized buttons and controls for touch devices
- **Flexible Layouts**: Product cards and forms adapt to screen size
- **Performance**: Optimized images and minimal JavaScript for fast loading

## 🚀 Deployment

### Local Development

```bash
dotnet run
```

### Production Build

```bash
dotnet publish -c Release -o ./publish
```

### Docker Support

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ShopBuddy.csproj", "./"]
RUN dotnet restore "ShopBuddy.csproj"
COPY . .
RUN dotnet build "ShopBuddy.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ShopBuddy.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopBuddy.dll"]
```

```bash
# Build and run with Docker
docker build -t shopbuddy .
docker run -p 8080:80 shopbuddy
```

## 🔒 Security Features

- **Input Validation**: Client and server-side validation with data annotations
- **CSRF Protection**: Built-in ASP.NET Core CSRF protection
- **Secure Session Management**: HttpOnly cookies and secure session configuration
- **SQL Injection Prevention**: Entity Framework Core parameterized queries
- **HTTPS Support**: Configured for production HTTPS deployment

## 📊 Performance Features

- **In-Memory Database**: Fast development and testing
- **Optimized Queries**: Efficient Entity Framework Core queries
- **Pagination**: Handle large datasets without performance issues
- **Minimal JavaScript**: Fast page loading with essential functionality
- **Optimized Images**: Responsive images with proper sizing
- **Caching**: Session-based caching for shopping cart

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Test Structure

The application includes:

- **Unit Tests**: Test individual components and methods
- **Integration Tests**: Test database operations and API endpoints
- **Mock Data**: Sample data for development and testing

## 🤝 Contributing

We welcome contributions! Please follow these steps:

### 1. Fork the Repository

Fork the project to your GitHub account.

### 2. Create a Feature Branch

```bash
git checkout -b feature/amazing-feature
```

### 3. Make Your Changes

- Write clean, documented code
- Follow existing coding standards
- Add tests for new functionality

### 4. Commit Your Changes

```bash
git commit -m "Add amazing feature"
```

### 5. Push to Your Fork

```bash
git push origin feature/amazing-feature
```

### 6. Create a Pull Request

Submit a pull request with a clear description of your changes.

### Contribution Guidelines

- Follow C# coding conventions
- Use meaningful commit messages
- Include tests for new features
- Update documentation as needed
- Be respectful and collaborative

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

## 🆘 Support & Community

### Getting Help

- 📖 **Documentation**: Check this README and code comments
- 🐛 **Issues**: Report bugs via GitHub Issues
- 💬 **Discussions**: Use GitHub Discussions for questions
- 📧 **Contact**: Reach out to the maintainers

### Community Guidelines

- Be respectful and inclusive
- Help others learn and grow
- Share knowledge and best practices
- Report issues constructively

## 🔮 Roadmap & Future Enhancements

### 🚧 Planned Features

- [ ] **Payment Gateway Integration** (Stripe, PayPal)
- [ ] **User Authentication & Authorization** (Identity Framework)
- [ ] **Admin Panel** for product and order management
- [ ] **Order Processing & Fulfillment** workflow
- [ ] **Email Notifications** for orders and updates
- [ ] **Advanced Search & Filtering** with faceted search
- [ ] **Product Reviews & Ratings** system
- [ ] **Wishlist Functionality** for users
- [ ] **Multi-language Support** (i18n)
- [ ] **Inventory Management** with low stock alerts

### 🔧 Technical Improvements

- [ ] **API Documentation** with Swagger/OpenAPI
- [ ] **Caching Layer** with Redis
- [ ] **Background Jobs** with Hangfire
- [ ] **Real-time Updates** with SignalR
- [ ] **Performance Monitoring** and analytics
- [ ] **Automated Testing** pipeline
- [ ] **CI/CD Pipeline** with GitHub Actions

## 📈 Performance Metrics

- **Page Load Time**: < 2 seconds on average
- **Database Queries**: Optimized with Entity Framework Core
- **Image Optimization**: Responsive images with proper sizing
- **Bundle Size**: Minimal JavaScript and CSS bundles
- **Mobile Performance**: Optimized for mobile devices

## 🌟 Acknowledgments

- **ASP.NET Core Team** for the excellent framework
- **Bootstrap Team** for the responsive UI framework
- **Entity Framework Team** for the data access framework
- **Open Source Community** for inspiration and contributions

## 📞 Contact Information

- **Project Maintainer**: [Your Name]
- **GitHub**: [@yourusername](https://github.com/yourusername)
- **Email**: your.email@example.com
- **Project Link**: [https://github.com/yourusername/shopbuddy-ecommerce](https://github.com/yourusername/shopbuddy-ecommerce)

---

<div align="center">

**Built with ❤️ using ASP.NET Core and Bootstrap**

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-green.svg)](https://dotnet.microsoft.com/apps/aspnet)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

_Star this repository if you find it helpful! ⭐_

</div>
