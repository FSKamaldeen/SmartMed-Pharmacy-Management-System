## SmartMed Pharmacy Management System

SmartMed is a comprehensive Windows Forms desktop application designed to streamline pharmacy operations. The system provides role-based access for Customers, Pharmacists, and Administrators, enabling efficient management of products, orders, prescriptions, and user accounts.

## ✨ Features

### Authentication & Authorization
- Secure login with role-based access (Customer, Pharmacist, Admin)
- User registration with email validation
- Session management across the application

#### Customer Features
- Browse products with search and category filters
- View product details with images and pricing
- Add/Remove items from shopping cart
- Update cart quantities
- Place orders with prescription upload
- View order history with status tracking
- Cancel pending orders
- Submit feedback and ratings for delivered orders
- Manage account profile
- View notifications

### Pharmacist Features
- View and update pharmacist profile
- Review uploaded prescriptions
- Verify or reject prescriptions with reason
- Decode prescriptions and notify customers
- Track unread prescription requests

### Admin Features
- Dashboard: View summary cards (Total Sales, Stock, Active Orders, Low Stock)
- Stock Monitoring: Track in-stock, out-of-stock, expiring, and discounted products
- Reports: Generate and export sales and stock reports
- User Management: Add, edit, delete users with role assignment
- Product Management: Add, edit, delete products with image upload
- Discount Management: Add/remove discounts with date ranges
- Order Management: View, edit, and delete orders
- Notification System: View and manage notifications

### Notification System
- Prescription upload notifications
- Prescription verification/rejection notifications
- Decoded prescription notifications
- Product request acknowledgments
- Real-time unread count badge

## Technologies Used
- Language: C# (.NET Framework 4.7.2)
- UI Framework: Windows Forms
- Database: SQL Server
- Data Access: ADO.NET (SqlClient)
- Configuration: App.config
