#!/bin/bash

# Interview Management System - Complete Setup Guide

echo "=========================================="
echo "Interview Management System Setup"
echo "=========================================="
echo ""

# Check prerequisites
echo "Checking prerequisites..."
which dotnet > /dev/null
if [ $? -ne 0 ]; then
    echo "Error: .NET SDK not found. Please install .NET 8 SDK."
    exit 1
fi

which node > /dev/null
if [ $? -ne 0 ]; then
    echo "Error: Node.js not found. Please install Node.js 18+."
    exit 1
fi

echo "✓ .NET SDK found"
echo "✓ Node.js found"
echo ""

# Backend setup
echo "=========================================="
echo "Setting up Backend..."
echo "=========================================="
cd InterviewManagement.Backend

echo "Restoring dependencies..."
dotnet restore

echo "Creating database..."
dotnet ef database update

echo ""
echo "Backend setup complete!"
echo "Backend will run on: https://localhost:5001"
echo ""

cd ..

# Frontend setup
echo "=========================================="
echo "Setting up Frontend..."
echo "=========================================="
cd InterviewManagement.Frontend

echo "Installing dependencies..."
npm install

echo ""
echo "Frontend setup complete!"
echo "Frontend will run on: http://localhost:3000"
echo ""

cd ..

echo "=========================================="
echo "Setup Complete!"
echo "=========================================="
echo ""
echo "To start the application:"
echo ""
echo "1. Backend (in InterviewManagement.Backend):"
echo "   dotnet run"
echo ""
echo "2. Frontend (in InterviewManagement.Frontend):"
echo "   npm run dev"
echo ""
echo "Then open:"
echo "  - Frontend: http://localhost:3000"
echo "  - API Docs: https://localhost:5001/swagger"
echo ""
