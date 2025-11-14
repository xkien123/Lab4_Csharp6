# Lab4 - RESTful API với JWT Authentication

## 📋 Mục lục

- [Tổng quan dự án](#tổng-quan-dự-án)
- [Kiến trúc hệ thống](#kiến-trúc-hệ-thống)
- [Cài đặt và Cấu hình](#cài-đặt-và-cấu-hình)
- [Cấu trúc dự án](#cấu-trúc-dự-án)
- [API Documentation](#api-documentation)
- [Frontend UI](#frontend-ui)
- [Bảo mật và JWT](#bảo-mật-và-jwt)
- [Best Practices](#best-practices)
- [Troubleshooting](#troubleshooting)
- [FAQ](#faq)

---

## 🎯 Tổng quan dự án

huhu

- **Backend**: RESTful API với Entity Framework Core và SQL Server
- **Authentication**: JWT Token-based authentication
- **Frontend**: Razor Pages với giao diện Liquid Glass (Glassmorphism)
- **Security**: API endpoints được bảo vệ bằng JWT

### Mục đích

Dự án này phục vụ như một mẫu hoàn chỉnh cho:
- Hiểu cách triển khai JWT authentication trong ASP.NET Core
- Học cách tạo RESTful API với CRUD operations
- Nắm vững cách tích hợp frontend với backend APIs
- Thực hành best practices trong phát triển web

### Công nghệ sử dụng

- **.NET**: ASP.NET Core 9.0
- **Database**: SQL Server với Entity Framework Core 9.0
- **Authentication**: JWT Bearer Authentication
- **Frontend**: Razor Pages, Bootstrap 5, JavaScript
- **UI Design**: Liquid Glass (Glassmorphism) với CSS3 animations

---

## 🏗️ Kiến trúc hệ thống

### Kiến trúc tổng thể

```
┌─────────────────────────────────────────────────┐
│              Frontend (Razor Pages)             │
│  - Login/Register Pages                          │
│  - Products Management Page                      │
│  - Liquid Glass UI Design                        │
└─────────────────┬───────────────────────────────┘
                  │ HTTP Requests
                  │ (JWT Token in Header)
┌─────────────────▼───────────────────────────────┐
│              API Controllers                     │
│  - AuthController (Public)                      │
│  - ProductsController (JWT Protected)            │
│  - UserInfoController (Public)                   │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│           Business Logic Layer                   │
│  - JwtService (Token Generation)                 │
│  - ApplicationDbContext (Data Access)           │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│              Database (SQL Server)               │
│  - UserInfo Table                               │
│  - Products Table                                │
└─────────────────────────────────────────────────┘
```

### Luồng xác thực JWT

```
1. User Register/Login
   ↓
2. AuthController generates JWT Token
   ↓
3. Frontend stores token in cookie
   ↓
4. Subsequent API requests include: 
   Authorization: Bearer {token}
   ↓
5. ProductsController validates token
   ↓
6. Access granted/denied based on validation
```

---

## ⚙️ Cài đặt và Cấu hình

### Yêu cầu hệ thống

- **.NET SDK**: 9.0 hoặc cao hơn
- **SQL Server**: SQL Server 2019+ hoặc LocalDB
- **IDE**: Visual Studio 2022 hoặc VS Code với C# extension
- **Browser**: Chrome, Edge, Firefox (hỗ trợ backdrop-filter)

### Cài đặt

#### Bước 1: Clone và Restore Packages

```bash
# Navigate to project directory
cd Lab4

# Restore NuGet packages
dotnet restore
```

#### Bước 2: Cấu hình Database

Mở `appsettings.json` và cập nhật connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER\\INSTANCE;Database=ApiSql;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**Ví dụ:**
- LocalDB: `Server=(localdb)\\mssqllocaldb;Database=ApiSql;...`
- Named Instance: `Server=LAPTOP-0TVHLIND\\MAY1;Database=ApiSql;...`

#### Bước 3: Cấu hình JWT Settings

Trong `appsettings.json`, điều chỉnh JWT settings nếu cần:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForJWTTokenGeneration123456789",
    "Issuer": "Lab4Api",
    "Audience": "Lab4Client",
    "ExpirationMinutes": 60
  }
}
```

**⚠️ Security Warning**: Trong production, SecretKey phải được lưu trữ trong:
- Azure Key Vault
- Environment Variables
- User Secrets (Development)

#### Bước 4: Build và Run

```bash
# Build project
dotnet build

# Run application
dotnet run
```

Ứng dụng sẽ chạy tại:
- **HTTPS**: `https://localhost:7135`
- **HTTP**: `http://localhost:5142`
- **Swagger UI**: `https://localhost:7135/swagger`

---

## 📁 Cấu trúc dự án

```
Lab4/
├── Controllers/              # API Controllers
│   ├── AuthController.cs     # Authentication (Register/Login)
│   ├── ProductsController.cs # Product CRUD (JWT Protected)
│   └── UserInfoController.cs # User CRUD (Public)
│
├── Models/                   # Data Models & DTOs
│   ├── UserInfo.cs           # User entity model
│   ├── Product.cs            # Product entity model
│   ├── LoginRequest.cs       # Login request DTO
│   ├── RegisterRequest.cs    # Register request DTO
│   └── AuthResponse.cs       # Authentication response DTO
│
├── Data/                     # Data Access Layer
│   └── ApplicationDbContext.cs  # EF Core DbContext
│
├── Services/                 # Business Logic Services
│   ├── IJwtService.cs        # JWT service interface
│   └── JwtService.cs         # JWT token generation
│
├── Pages/                    # Razor Pages (Frontend)
│   ├── _Layout.cshtml        # Master layout với Liquid Glass design
│   ├── _ViewImports.cshtml   # View imports
│   ├── _ViewStart.cshtml     # View start configuration
│   ├── Index.cshtml          # Home page (redirects)
│   ├── Index.cshtml.cs       # Home page code-behind
│   ├── Login.cshtml          # Login page
│   ├── Login.cshtml.cs       # Login page code-behind
│   ├── Register.cshtml        # Registration page
│   ├── Register.cshtml.cs    # Registration page code-behind
│   ├── Products.cshtml       # Product management page
│   └── Products.cshtml.cs    # Products page code-behind
│
├── Properties/               # Application properties
│   └── launchSettings.json   # Launch configuration
│
├── Program.cs                # Application entry point & configuration
├── appsettings.json          # Application settings
├── appsettings.Development.json  # Development settings
└── Lab4.csproj               # Project file
```

---

## 📚 API Documentation

### Base URL

- Development: `https://localhost:7135/api`
- Production: `https://yourdomain.com/api`

### Authentication

Tất cả API endpoints yêu cầu JWT (trừ `/api/Auth/*` và `/api/UserInfo/*`) phải bao gồm header:

```
Authorization: Bearer {your-jwt-token}
```

---

### 🔓 Public Endpoints

#### 1. Register User

Đăng ký người dùng mới và nhận JWT token.

**Endpoint**: `POST /api/Auth/register`

**Request Body**:
```json
{
  "firstName": "Duy",
  "lastName": "Anh",
  "userName": "DuyAnh",
  "email": "DuyAnh@fpoly.fpt",
  "password": "123"
}
```

**Response (200 OK)**:
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userName": "DuyAnh",
  "email": "DuyAnh@fpoly.fpt",
  "message": "Registration successful"
}
```

**Response (400 Bad Request)**:
```json
{
  "success": false,
  "message": "Username already exists"
}
```

**Validation Rules**:
- `userName`: Required, unique
- `email`: Required, valid email format, unique
- `password`: Required, minimum length (currently no validation, but should be added)

**Common Errors**:
- `400`: Username or email already exists
- `400`: Missing required fields
- `500`: Database error

---

#### 2. Login

Đăng nhập và nhận JWT token.

**Endpoint**: `POST /api/Auth/login`

**Request Body**:
```json
{
  "userName": "DuyAnh",
  "password": "123"
}
```

**Response (200 OK)**:
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userName": "DuyAnh",
  "email": "DuyAnh@fpoly.fpt",
  "message": "Login successful"
}
```

**Response (401 Unauthorized)**:
```json
{
  "success": false,
  "message": "Invalid username or password"
}
```

**Security Note**: 
- ⚠️ Password được lưu dạng plain text trong demo này
- ✅ Trong production, PHẢI hash password bằng BCrypt hoặc ASP.NET Core Identity

---

#### 3. Get All Users

Lấy danh sách tất cả users (Public endpoint).

**Endpoint**: `GET /api/UserInfo`

**Response (200 OK)**:
```json
[
  {
    "userId": 1,
    "firstName": "Duy",
    "lastName": "Anh",
    "userName": "DuyAnh",
    "email": "DuyAnh@fpoly.fpt",
    "password": "123",
    "createdDate": "2021-01-01T12:00:00"
  }
]
```

---

#### 4. Get User by ID

**Endpoint**: `GET /api/UserInfo/{id}`

**Response (200 OK)**:
```json
{
  "userId": 1,
  "firstName": "Duy",
  "lastName": "Anh",
  "userName": "DuyAnh",
  "email": "DuyAnh@fpoly.fpt",
  "password": "123",
  "createdDate": "2021-01-01T12:00:00"
}
```

**Response (404 Not Found)**:
```json
{
  "message": "User not found"
}
```

---

#### 5. Create User (Direct)

**Endpoint**: `POST /api/UserInfo`

**Request Body**:
```json
{
  "firstName": "Jane",
  "lastName": "Smith",
  "userName": "janesmith",
  "email": "jane@example.com",
  "password": "password123"
}
```

---

#### 6. Update User

**Endpoint**: `PUT /api/UserInfo/{id}`

**Request Body**: (Same as Create, include userId)

---

#### 7. Delete User

**Endpoint**: `DELETE /api/UserInfo/{id}`

**Response**: `204 No Content` (success)

---

### 🔒 Protected Endpoints (JWT Required)

Tất cả endpoints dưới đây yêu cầu JWT token trong header `Authorization`.

#### 1. Get All Products

**Endpoint**: `GET /api/Products`

**Headers**:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK)**:
```json
[
  {
    "productId": 1,
    "productName": "Laptop",
    "description": "High-performance laptop",
    "price": 999.99,
    "stockQuantity": 50,
    "createdDate": "2024-01-01T10:00:00"
  }
]
```

**Response (401 Unauthorized)**:
```json
{
  "message": "Unauthorized"
}
```

---

#### 2. Get Product by ID

**Endpoint**: `GET /api/Products/{id}`

**Example**: `GET /api/Products/1`

**Response**: Single product object

---

#### 3. Create Product

**Endpoint**: `POST /api/Products`

**Request Body**:
```json
{
  "productName": "Laptop",
  "description": "High-performance laptop",
  "price": 999.99,
  "stockQuantity": 50
}
```

**Response (201 Created)**:
```json
{
  "productId": 1,
  "productName": "Laptop",
  "description": "High-performance laptop",
  "price": 999.99,
  "stockQuantity": 50,
  "createdDate": "2024-01-01T10:00:00"
}
```

**Validation**:
- `productName`: Required, max 200 characters
- `price`: Required, decimal
- `description`: Optional, max 500 characters
- `stockQuantity`: Optional, integer

---

#### 4. Update Product

**Endpoint**: `PUT /api/Products/{id}`

**Request Body**:
```json
{
  "productId": 1,
  "productName": "Updated Laptop",
  "description": "Updated description",
  "price": 1099.99,
  "stockQuantity": 45
}
```

**Response**: `204 No Content` (success)

**Important**: `productId` trong body phải khớp với `id` trong URL.

---

#### 5. Delete Product

**Endpoint**: `DELETE /api/Products/{id}`

**Response**: `204 No Content` (success)

---

## 🎨 Frontend UI

### Liquid Glass Design

Giao diện sử dụng phong cách **Liquid Glass (Glassmorphism)** với các đặc điểm:

- **Frosted Glass Effect**: Backdrop blur và transparency
- **Smooth Animations**: CSS animations mượt mà
- **White Background**: Nền trắng với gradient nhẹ
- **Modern Typography**: Inter font family
- **Responsive Design**: Tối ưu cho mobile và desktop

### Trang chính

#### 1. Login Page (`/Login`)

**Chức năng**:
- Form đăng nhập với username và password
- Gọi API `POST /api/Auth/login`
- Lưu JWT token vào cookie
- Redirect đến `/Products` sau khi đăng nhập thành công

**Features**:
- Real-time validation
- Error handling với user-friendly messages
- Auto-redirect nếu đã đăng nhập

#### 2. Register Page (`/Register`)

**Chức năng**:
- Form đăng ký với đầy đủ thông tin user
- Gọi API `POST /api/Auth/register`
- Tự động đăng nhập sau khi đăng ký
- Redirect đến `/Products`

**Validation**:
- Client-side validation
- Server-side validation (unique username/email)

#### 3. Products Page (`/Products`)

**Chức năng**:
- Hiển thị bảng sản phẩm
- Thêm sản phẩm mới (Modal)
- Chỉnh sửa sản phẩm (Modal)
- Xóa sản phẩm (với confirmation)

**API Calls**:
- `GET /api/Products` - Load danh sách
- `POST /api/Products` - Thêm mới
- `PUT /api/Products/{id}` - Cập nhật
- `DELETE /api/Products/{id}` - Xóa

**Features**:
- Auto-refresh sau CRUD operations
- JWT token tự động được thêm vào headers
- Redirect to login nếu token hết hạn (401)

---

## 🔐 Bảo mật và JWT

### JWT Token Structure

JWT token bao gồm 3 phần (Base64 encoded):

```
header.payload.signature
```

**Header**:
```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

**Payload** (Claims):
```json
{
  "nameid": "1",
  "name": "DuyAnh",
  "email": "DuyAnh@fpoly.fpt",
  "jti": "unique-token-id",
  "exp": 1234567890,
  "iss": "Lab4Api",
  "aud": "Lab4Client"
}
```

### Token Generation (JwtService.cs)

```csharp
public string GenerateToken(UserInfo user)
{
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };
    
    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
        signingCredentials: credentials
    );
    
    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

### Token Validation

Trong `Program.cs`, JWT middleware được cấu hình:

```csharp
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});
```

### Security Best Practices

#### ✅ Nên làm:

1. **Secret Key Management**:
   ```csharp
   // Development - User Secrets
   dotnet user-secrets set "JwtSettings:SecretKey" "your-secret-key"
   
   // Production - Environment Variables
   var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");
   ```

2. **Password Hashing**:
   ```csharp
   // Install: BCrypt.Net-Next
   using BCrypt.Net;
   
   // Hash password
   string hashedPassword = BCrypt.HashPassword(password);
   
   // Verify password
   bool isValid = BCrypt.Verify(password, hashedPassword);
   ```

3. **HTTPS Only**: Luôn sử dụng HTTPS trong production

4. **Token Expiration**: Đặt expiration time hợp lý (15-60 phút)

5. **Refresh Tokens**: Implement refresh token mechanism cho long-lived sessions

#### ❌ Không nên:

- ❌ Hardcode secret key trong code
- ❌ Lưu password dạng plain text (như trong demo này)
- ❌ Expose JWT secret key trong client-side code
- ❌ Sử dụng token quá lâu (không có expiration)
- ❌ Bỏ qua HTTPS trong production

---

## 💻 Component Details

### 1. ApplicationDbContext.cs

**Vai trò**: Quản lý kết nối database và DbSets.

```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<UserInfo> UserInfos { get; set; }
    public DbSet<Product> Products { get; set; }
}
```

**Cấu hình**:
- Indexes cho `UserName` và `Email` (unique)
- Default values cho `CreatedDate`
- SQL Server specific configurations

**Best Practices**:
- ✅ Use DbContext pooling trong production
- ✅ Implement repository pattern cho complex applications
- ✅ Use migrations thay vì `EnsureCreated()` trong production

---

### 2. JwtService.cs

**Vai trò**: Tạo và quản lý JWT tokens.

**Dependencies**:
- `IConfiguration` - Đọc JWT settings từ appsettings.json

**Methods**:
- `GenerateToken(UserInfo user)`: Tạo JWT token từ user info

**Token Claims**:
- `NameIdentifier`: User ID
- `Name`: Username
- `Email`: User email
- `Jti`: Unique token identifier

---

### 3. AuthController.cs

**Vai trò**: Xử lý authentication (Register/Login).

**Endpoints**:
- `POST /api/Auth/register`: Đăng ký user mới
- `POST /api/Auth/login`: Đăng nhập và nhận token

**Error Handling**:
- Validation errors → 400 Bad Request
- Duplicate username/email → 400 Bad Request
- Invalid credentials → 401 Unauthorized
- Server errors → 500 Internal Server Error

---

### 4. ProductsController.cs

**Vai trò**: Quản lý CRUD operations cho Products.

**Security**:
- `[Authorize]` attribute trên toàn bộ controller
- Yêu cầu valid JWT token

**Endpoints**:
- `GET /api/Products`: Lấy tất cả products
- `GET /api/Products/{id}`: Lấy product theo ID
- `POST /api/Products`: Tạo product mới
- `PUT /api/Products/{id}`: Cập nhật product
- `DELETE /api/Products/{id}`: Xóa product

**Concurrency Handling**:
- `DbUpdateConcurrencyException` được xử lý riêng
- Kiểm tra product existence trước khi update

---

### 5. UserInfoController.cs

**Vai trò**: Quản lý CRUD operations cho Users (Public endpoint).

**Note**: Controller này không có `[Authorize]` để cho phép public access.

---

## 🎯 Best Practices

### 1. Error Handling

**Current Implementation**:
```csharp
try
{
    // Business logic
}
catch (Exception ex)
{
    return StatusCode(500, new { message = $"An error occurred: {ex.Message}" });
}
```

**Recommended Improvement**:
```csharp
// Create custom exception classes
public class NotFoundException : Exception { }
public class ValidationException : Exception { }

// Use global exception handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>();
        // Log exception
        // Return appropriate response
    });
});
```

### 2. Logging

**Add Structured Logging**:
```csharp
// Install: Serilog.AspNetCore

builder.Services.AddSerilog(config =>
{
    config.WriteTo.Console()
          .WriteTo.File("logs/app.log");
});
```

### 3. Validation

**Use Data Annotations & FluentValidation**:
```csharp
// Install: FluentValidation.AspNetCore

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50);
            
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
            
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)");
    }
}
```

### 4. API Versioning

**Add API Versioning**:
```csharp
// Install: Microsoft.AspNetCore.Mvc.Versioning

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
});
```

### 5. CORS Configuration

**Current**: Allow all origins (Development only)

**Production Recommendation**:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});
```

---

## 🐛 Troubleshooting

### Lỗi phổ biến và giải pháp

#### 1. Database Connection Error

**Lỗi**: `Cannot open database "ApiSql"`

**Nguyên nhân**:
- SQL Server chưa chạy
- Connection string sai
- Database không tồn tại

**Giải pháp**:
```bash
# Kiểm tra SQL Server đang chạy
# Windows: Services.msc → SQL Server (INSTANCE_NAME)

# Kiểm tra connection string trong appsettings.json
# Đảm bảo Server name đúng

# Tạo database thủ công nếu cần
CREATE DATABASE ApiSql;
```

---

#### 2. JWT Token Invalid

**Lỗi**: `401 Unauthorized` khi gọi API

**Nguyên nhân**:
- Token hết hạn
- Token không hợp lệ
- Secret key không khớp

**Giải pháp**:
```csharp
// Kiểm tra token expiration
var handler = new JwtSecurityTokenHandler();
var token = handler.ReadJwtToken(jwtToken);
var expiration = token.ValidTo;

// Verify token
var validationParameters = new TokenValidationParameters { /* ... */ };
handler.ValidateToken(jwtToken, validationParameters, out _);
```

**Debug Steps**:
1. Decode token tại https://jwt.io
2. Kiểm tra `exp` claim
3. Verify secret key trong appsettings.json
4. Check issuer và audience

---

#### 3. CORS Error

**Lỗi**: `Access to fetch at '...' from origin '...' has been blocked by CORS policy`

**Giải pháp**:
```csharp
// Đảm bảo CORS được enable trong Program.cs
app.UseCors("AllowAll"); // Development

// Kiểm tra CORS policy trong production
```

---

#### 4. Entity Framework Migration Issues

**Lỗi**: `EnsureCreated()` không hoạt động

**Best Practice**: Sử dụng Migrations thay vì EnsureCreated()

```bash
# Create migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

---

#### 5. Frontend API Call Fails

**Lỗi**: Button không hoạt động hoặc lỗi console

**Debug Steps**:
1. Mở Browser DevTools (F12)
2. Kiểm tra Console tab cho JavaScript errors
3. Kiểm tra Network tab cho API request/response
4. Verify JWT token trong cookie:
   ```javascript
   document.cookie.split(';').find(c => c.includes('authToken'))
   ```

---

## ❓ FAQ

### 1. Tại sao password không được hash?

**Trả lời**: Đây là demo project để học tập. Trong production, PHẢI hash password:

```csharp
// Recommended: BCrypt
using BCrypt.Net;

var hashedPassword = BCrypt.HashPassword(password);
```

### 2. Token hết hạn sau bao lâu?

**Trả lời**: Mặc định 60 phút (cấu hình trong `JwtSettings.ExpirationMinutes`). Có thể thay đổi trong `appsettings.json`.

### 3. Làm thế nào để extend token expiration?

**Có 2 cách**:

**Cách 1**: Tăng `ExpirationMinutes` trong appsettings.json
```json
{
  "JwtSettings": {
    "ExpirationMinutes": 1440  // 24 hours
  }
}
```

**Cách 2**: Implement Refresh Token mechanism (recommended)

### 4. Tại sao Products API cần JWT nhưng UserInfo API thì không?

**Trả lời**: Đây là design choice của project. Products được bảo vệ để:
- Chỉ authenticated users mới có thể quản lý products
- UserInfo API public để dễ testing

Trong production, có thể bảo vệ UserInfo API hoặc giới hạn quyền truy cập.

### 5. Làm thế nào để test API với Postman?

**Steps**:
1. Gọi `POST /api/Auth/login` để lấy token
2. Copy token từ response
3. Trong Postman, thêm header:
   ```
   Authorization: Bearer {paste-token-here}
   ```
4. Gọi các protected endpoints

**Hoặc sử dụng Swagger UI**:
1. Vào `/swagger`
2. Gọi `/api/Auth/login`
3. Copy token
4. Click "Authorize" button
5. Nhập: `Bearer {token}`
6. Tất cả requests sẽ tự động include token

### 6. Frontend lưu token ở đâu?

**Trả lời**: Token được lưu trong HTTP-only cookie (qua JavaScript):

```javascript
document.cookie = `authToken=${token}; path=/; max-age=3600`;
```

**Security Note**: Trong production, nên:
- Sử dụng HttpOnly cookies (server-side)
- Hoặc localStorage với XSS protection
- Implement CSRF protection

### 7. Có thể sử dụng Identity Framework không?

**Trả lời**: Có! ASP.NET Core Identity cung cấp:
- Built-in password hashing
- User management
- Role-based authorization
- Token generation

**Migration path**:
```csharp
// Install: Microsoft.AspNetCore.Identity.EntityFrameworkCore

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
```

### 8. Làm thế nào để deploy lên production?

**Steps**:
1. Update connection string
2. Set JWT secret key trong environment variables
3. Enable HTTPS
4. Configure CORS cho specific origins
5. Use production database
6. Enable detailed error pages (Development only)
7. Set up logging
8. Configure reverse proxy (nginx/IIS)

**Azure Deployment Example**:
```bash
# Build for production
dotnet publish -c Release

# Deploy to Azure App Service
az webapp deploy --name lab4-app --resource-group lab4-rg --src-path ./bin/Release/net9.0/publish
```

---

## 📝 Code Examples

### Example 1: Calling Products API from JavaScript

```javascript
async function loadProducts() {
    const token = getAuthToken(); // Get from cookie
    if (!token) {
        window.location.href = '/Login';
        return;
    }

    try {
        const response = await fetch('/api/Products', {
            headers: {
                'Authorization': 'Bearer ' + token
            }
        });

        if (response.status === 401) {
            // Token expired, redirect to login
            window.location.href = '/Login';
            return;
        }

        const products = await response.json();
        renderProducts(products);
    } catch (error) {
        console.error('Error loading products:', error);
    }
}
```

### Example 2: Register User via API

```csharp
// Using HttpClient in C#
var client = new HttpClient();
var registerData = new
{
    firstName = "John",
    lastName = "Doe",
    userName = "johndoe",
    email = "john@example.com",
    password = "password123"
};

var json = JsonSerializer.Serialize(registerData);
var content = new StringContent(json, Encoding.UTF8, "application/json");

var response = await client.PostAsync("https://localhost:7135/api/Auth/register", content);
var result = await response.Content.ReadAsStringAsync();
```

### Example 3: Custom JWT Claims

```csharp
// Add custom claims
var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
    new Claim(ClaimTypes.Name, user.UserName),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim("Role", "Admin"), // Custom claim
    new Claim("Department", "IT") // Custom claim
};
```

---

## 🔄 Migration từ Demo sang Production

### Checklist

- [ ] Implement password hashing (BCrypt)
- [ ] Move JWT secret to secure storage
- [ ] Add input validation và sanitization
- [ ] Implement proper error handling
- [ ] Add logging (Serilog/NLog)
- [ ] Set up database migrations
- [ ] Configure CORS properly
- [ ] Enable HTTPS
- [ ] Add rate limiting
- [ ] Implement refresh tokens
- [ ] Add API versioning
- [ ] Set up monitoring và health checks
- [ ] Configure CI/CD pipeline
- [ ] Add unit tests và integration tests
- [ ] Document API với Swagger/OpenAPI
- [ ] Set up backup strategy

---

## 📚 Tài liệu tham khảo

### Official Documentation

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [JWT Authentication in ASP.NET Core](https://docs.microsoft.com/aspnet/core/security/authentication/jwt-authn)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Razor Pages](https://docs.microsoft.com/aspnet/core/razor-pages)

### Additional Resources

- [JWT.io](https://jwt.io) - JWT token decoder và validator
- [OWASP Top 10](https://owasp.org/www-project-top-ten/) - Security best practices
- [REST API Best Practices](https://restfulapi.net/) - REST design guidelines

---

## 👥 Contributors

- **Project**: Lab4 - C# Programming Course
- **Institution**: FPT University / FPT Polytechnic

---

## 📄 License

This project is created for educational purposes as part of the C# Programming course.

---

## 🆘 Support

Nếu gặp vấn đề:

1. Kiểm tra [Troubleshooting](#troubleshooting) section
2. Xem console logs trong browser (F12)
3. Kiểm tra application logs
4. Verify database connection
5. Check JWT token expiration

---

**Last Updated**: 2024
**Version**: 1.0.0
**Framework**: ASP.NET Core 9.0

