#!/bin/bash

echo "🚀 Starting ShopBuddy E-commerce Platform..."
echo "📦 Building application..."
dotnet build --verbosity quiet

if [ $? -eq 0 ]; then
    echo "✅ Build successful!"
    echo "🌐 Starting application..."
    echo "📱 Access the application at:"
    echo "   - https://localhost:7001"
    echo "   - http://localhost:5000"
    echo ""
    echo "🛑 Press Ctrl+C to stop the application"
    echo ""
    dotnet run
else
    echo "❌ Build failed! Please check the errors above."
    exit 1
fi
