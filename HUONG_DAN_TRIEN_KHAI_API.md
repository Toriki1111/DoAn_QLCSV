# HƯỚNG DẪN TRIỂN KHAI VÀ KẾT NỐI API

## MỤC LỤC

1. Giới thiệu tổng quan
2. Cấu trúc dự án
3. Cấu hình kết nối API
4. Các endpoint API có sẵn
5. Hướng dẫn sử dụng Services
6. Xử lý Authentication
7. Xử lý lỗi và Response
8. Kiểm tra kết nối
9. Triển khai lên môi trường Production

---

## 1. GIỚI THIỆU TỔNG QUAN

Dự án này là một ứng dụng WPF (.NET 8.0) quản lý cựu sinh viên, sử dụng kiến trúc Client-Server với:

- Frontend: WPF Application (C#)
- Backend: RESTful API
- Giao thức: HTTP/HTTPS
- Format dữ liệu: JSON
- Authentication: JWT Bearer Token

---

## 2. CẤU TRÚC DỰ ÁN

### 2.1 Cấu trúc thư mục chính

```
DoAn_QLCSV/
├── Models/
│   ├── ApiConfig.cs          # Cấu hình URL và endpoints
│   └── ApiResponse.cs        # Các model request/response
├── Services/
│   ├── BaseApiService.cs     # Service cơ sở cho tất cả API calls
│   ├── AuthService.cs        # Xác thực (Login, Register, v.v.)
│   ├── AdminService.cs       # Quản lý Admin (Users, Faculties, v.v.)
│   ├── AlumniService.cs      # Quản lý Alumni (Profile, Connections)
│   └── EventService.cs       # Quản lý Events
└── Views/
    ├── Authentication/       # Các màn hình đăng nhập, đăng ký
    ├── Admin/               # Các màn hình quản trị
    └── Student/             # Các màn hình sinh viên
```

### 2.2 Luồng hoạt động

```
View (XAML)
    ↓
ViewModel/Code-behind
    ↓
Service Layer (AuthService, AdminService, etc.)
    ↓
BaseApiService (HttpClient)
    ↓
Backend API (REST)
    ↓
Database
```

---

## 3. CẤU HÌNH KẾT NỐI API

### 3.1 File cấu hình chính: ApiConfig.cs

Đường dẫn: `Models/ApiConfig.cs`

```csharp
public class ApiConfig
{
    // URL cơ sở của API
    public static string BaseUrl { get; set; } = "http://localhost:5083";

    public static class Endpoints
    {
        // Authentication endpoints
        public const string Register = "/api/auth/register";
        public const string Login = "/api/auth/login";
        public const string VerifyEmail = "/api/auth/verify-email";

        // Faculty & Major endpoints
        public const string Faculties = "/api/faculties";
        public const string Majors = "/api/majors";

        // User endpoints
        public const string Users = "/api/users";

        // Alumni endpoints
        public const string AlumniMe = "/api/alumni/me";
        public const string Alumni = "/api/alumni";

        // Event endpoints
        public const string Events = "/api/events";

        // Và nhiều endpoints khác...
    }
}
```

### 3.2 Thay đổi URL API

**Cách 1: Thay đổi trực tiếp trong code**
Mở file `Models/ApiConfig.cs` và sửa dòng:

```csharp
public static string BaseUrl { get; set; } = "http://localhost:5083";
```

Thành:

```csharp
public static string BaseUrl { get; set; } = "http://your-api-url.com";
```

**Cách 2: Thay đổi động khi chạy ứng dụng**

```csharp
// Trong App.xaml.cs hoặc MainWindow
ApiConfig.BaseUrl = "https://api.production.com";
```

### 3.3 Các môi trường triển khai

**Development (Phát triển)**

```csharp
ApiConfig.BaseUrl = "http://localhost:5083";
```

**Staging (Kiểm thử)**

```csharp
ApiConfig.BaseUrl = "https://staging-api.yourdomain.com";
```

**Production (Sản xuất)**

```csharp
ApiConfig.BaseUrl = "https://api.yourdomain.com";
```

## 5. CÁC ENDPOINT API CÓ SẴN

### 5.1 Authentication Endpoints

**POST /api/auth/register**

- Mô tả: Đăng ký tài khoản mới
- Request Body:

```json
{
  "email": "student@example.com",
  "fullName": "Nguyen Van A",
  "password": "Password123!"
}
```

- Response:

```json
{
  "success": true,
  "message": "Đăng ký thành công. Vui lòng kiểm tra email để xác thực.",
  "token": "verification-token",
  "userId": 1
}
```

**POST /api/auth/login**

- Mô tả: Đăng nhập
- Request Body:

```json
{
  "email": "student@example.com",
  "password": "Password123!"
}
```

- Response:

```json
{
  "success": true,
  "message": "Đăng nhập thành công",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "role": "Student",
  "profileCompleted": true
}
```

**POST /api/auth/verify-email**

- Mô tả: Xác thực email
- Request Body:

```json
{
  "token": "verification-token-from-email"
}
```

**GET /api/auth/me**

- Mô tả: Lấy thông tin user hiện tại
- Headers: `Authorization: Bearer {token}`
- Response:

```json
{
  "id": 1,
  "fullName": "Nguyen Van A",
  "email": "student@example.com",
  "role": "Student",
  "emailVerified": true
}
```

**POST /api/auth/complete-profile**

- Mô tả: Hoàn thiện hồ sơ sau đăng ký
- Headers: `Authorization: Bearer {token}`
- Request Body:

```json
{
  "studentId": "SV001",
  "graduationYear": 2023,
  "facultyId": 1,
  "majorId": 1
}
```

**POST /api/auth/change-password**

- Mô tả: Đổi mật khẩu
- Headers: `Authorization: Bearer {token}`
- Request Body:

```json
{
  "oldPassword": "OldPassword123!",
  "newPassword": "NewPassword123!"
}
```

**POST /api/auth/forgot-password**

- Mô tả: Quên mật khẩu
- Request Body:

```json
{
  "email": "student@example.com"
}
```

**POST /api/auth/reset-password**

- Mô tả: Reset mật khẩu
- Request Body:

```json
{
  "token": "reset-token-from-email",
  "newPassword": "NewPassword123!"
}
```

### 5.2 Faculty & Major Endpoints

**GET /api/faculties**

- Mô tả: Lấy danh sách khoa
- Response:

```json
[
  {
    "id": 1,
    "name": "Công nghệ thông tin",
    "shortName": "CNTT",
    "description": "Khoa Công nghệ thông tin"
  }
]
```

**POST /api/faculties**

- Mô tả: Tạo khoa mới (Admin)
- Headers: `Authorization: Bearer {token}`
- Request Body:

```json
{
  "name": "Công nghệ thông tin",
  "shortName": "CNTT",
  "description": "Khoa Công nghệ thông tin"
}
```

**GET /api/faculties/{id}**

- Mô tả: Lấy thông tin chi tiết khoa

**GET /api/majors**

- Mô tả: Lấy danh sách ngành
- Response:

```json
[
  {
    "id": 1,
    "name": "Khoa học máy tính",
    "code": "CS",
    "facultyId": 1,
    "facultyName": "Công nghệ thông tin"
  }
]
```

**POST /api/majors**

- Mô tả: Tạo ngành mới (Admin)
- Request Body:

```json
{
  "name": "Khoa học máy tính",
  "facultyId": 1,
  "code": "CS"
}
```

**GET /api/faculties/{id}/majors**

- Mô tả: Lấy danh sách ngành theo khoa

### 5.3 User Management Endpoints (Admin)

**GET /api/users**

- Mô tả: Lấy danh sách users
- Headers: `Authorization: Bearer {token}`
- Query params: `pageNumber=1&pageSize=10`
- Response:

```json
{
  "items": [
    {
      "id": 1,
      "fullName": "Nguyen Van A",
      "email": "student@example.com",
      "role": "Student",
      "isActive": true,
      "emailVerified": true,
      "createdAt": "2024-01-01T00:00:00Z"
    }
  ],
  "totalCount": 100,
  "pageNumber": 1,
  "pageSize": 10
}
```

**GET /api/users/{id}**

- Mô tả: Lấy thông tin chi tiết user

**PUT /api/users/{id}/role**

- Mô tả: Cập nhật role user
- Request Body:

```json
{
  "role": "Admin"
}
```

**PUT /api/users/{id}/status**

- Mô tả: Kích hoạt/Vô hiệu hóa user
- Request Body:

```json
{
  "isActive": true
}
```

### 5.4 Alumni Endpoints

**GET /api/alumni/me**

- Mô tả: Lấy profile cựu sinh viên hiện tại
- Headers: `Authorization: Bearer {token}`
- Response:

```json
{
  "id": 1,
  "userId": 1,
  "fullName": "Nguyen Van A",
  "email": "student@example.com",
  "studentId": "SV001",
  "graduationYear": 2023,
  "facultyName": "Công nghệ thông tin",
  "majorName": "Khoa học máy tính",
  "currentPosition": "Software Engineer",
  "company": "ABC Company",
  "city": "Ho Chi Minh",
  "isPublic": true
}
```

**PUT /api/alumni/me**

- Mô tả: Cập nhật profile
- Request Body:

```json
{
  "currentPosition": "Senior Developer",
  "company": "XYZ Corp",
  "companyIndustry": "Technology",
  "city": "Ha Noi",
  "country": "Vietnam",
  "bio": "Experienced developer...",
  "linkedinUrl": "https://linkedin.com/in/...",
  "facebookUrl": "https://facebook.com/..."
}
```

**PUT /api/alumni/me/privacy**

- Mô tả: Thay đổi chế độ hiển thị profile
- Request Body:

```json
{
  "isPublic": true
}
```

**GET /api/alumni**

- Mô tả: Tìm kiếm cựu sinh viên
- Query params: `pageNumber=1&pageSize=10&city=HCM&facultyName=CNTT&graduationYear=2023`

**GET /api/alumni/{id}**

- Mô tả: Xem chi tiết cựu sinh viên

### 5.5 Event Endpoints

**GET /api/events**

- Mô tả: Lấy danh sách sự kiện
- Query params: `pageNumber=1&pageSize=10&keyword=workshop`
- Response:

```json
{
  "items": [
    {
      "id": 1,
      "title": "Workshop AI",
      "description": "...",
      "eventDate": "2024-12-20T14:00:00Z",
      "location": "Hội trường A",
      "isOnline": false,
      "maxParticipants": 100,
      "registeredCount": 45
    }
  ],
  "totalCount": 10,
  "pageNumber": 1,
  "pageSize": 10
}
```

**POST /api/events**

- Mô tả: Tạo sự kiện mới (Admin)
- Request Body:

```json
{
  "title": "Workshop AI",
  "description": "Hội thảo về AI",
  "eventDate": "2024-12-20T14:00:00Z",
  "location": "Hội trường A",
  "isOnline": false,
  "meetLink": null,
  "maxParticipants": 100,
  "thumbnailUrl": "https://..."
}
```

**GET /api/events/{id}**

- Mô tả: Lấy chi tiết sự kiện

**PUT /api/events/{id}**

- Mô tả: Cập nhật sự kiện (Admin)

**DELETE /api/events/{id}**

- Mô tả: Xóa sự kiện (Admin)

**POST /api/events/{id}/register**

- Mô tả: Đăng ký tham gia sự kiện
- Headers: `Authorization: Bearer {token}`

**POST /api/events/{id}/cancel**

- Mô tả: Hủy đăng ký sự kiện

**GET /api/events/my-registrations**

- Mô tả: Lấy danh sách sự kiện đã đăng ký

### 5.6 Batch Endpoints

**GET /api/batches**

- Mô tả: Lấy danh sách khóa học

**POST /api/batches**

- Mô tả: Tạo khóa học mới (Admin)
- Request Body:

```json
{
  "name": "K17",
  "graduationYear": 2023,
  "startYear": 2019,
  "description": "Khóa 17"
}
```

---

## 6. HƯỚNG DẪN SỬ DỤNG SERVICES

### 6.1 BaseApiService

Đây là service cơ sở cho tất cả các API calls. Nó cung cấp:

- HttpClient được cấu hình sẵn
- Quản lý JWT Token
- Các method GET, POST, PUT, DELETE chuẩn
- Xử lý lỗi tự động

**Các method chính:**

```csharp
// GET request với ApiResponse wrapper
protected async Task<ApiResponse<T>> GetAsync<T>(string endpoint)

// POST request với ApiResponse wrapper
protected async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? data = null)

// PUT request với ApiResponse wrapper
protected async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data)

// DELETE request
protected async Task<ApiResponse<bool>> DeleteAsync(string endpoint)

// Direct methods (không wrap trong ApiResponse)
protected async Task<T?> GetDirectAsync<T>(string endpoint) where T : class
protected async Task<T?> PostDirectAsync<T>(string endpoint, object? data = null) where T : class
protected async Task<T?> PutDirectAsync<T>(string endpoint, object? data = null) where T : class
protected async Task<T?> DeleteDirectAsync<T>(string endpoint) where T : class
```

**Quản lý Token:**

```csharp
// Lưu token sau khi đăng nhập
BaseApiService.SetAuthToken(loginResponse.Token);

// Lấy token hiện tại
var token = BaseApiService.GetAuthToken();

// Xóa token khi đăng xuất
BaseApiService.ClearAuthToken();
```

### 6.2 AuthService

Service xử lý xác thực người dùng.

**Ví dụ sử dụng:**

```csharp
// Khởi tạo
var authService = new AuthService();

// Đăng nhập
var loginRequest = new LoginRequest
{
    Email = "student@example.com",
    Password = "Password123!"
};
var response = await authService.LoginAsync(loginRequest);

if (response.Success)
{
    // Lưu token
    BaseApiService.SetAuthToken(response.Token);

    // Chuyển màn hình
    if (response.Role == "Admin")
    {
        var adminWindow = new AdminWindow();
        adminWindow.Show();
    }
    else
    {
        var studentWindow = new StudentWindow();
        studentWindow.Show();
    }
}

// Đăng ký
var registerRequest = new RegisterRequest
{
    Email = "new@example.com",
    FullName = "Nguyen Van B",
    Password = "Password123!"
};
var registerResponse = await authService.RegisterAsync(registerRequest);

// Xác thực email
var verifyRequest = new VerifyEmailRequest { Token = "token-from-email" };
var verifyResponse = await authService.VerifyEmailAsync(verifyRequest);

// Hoàn thiện profile
var completeProfileRequest = new CompleteProfileRequest
{
    StudentId = "SV002",
    GraduationYear = 2023,
    FacultyId = 1,
    MajorId = 1
};
var profileResponse = await authService.CompleteProfileAsync(completeProfileRequest);

// Lấy thông tin user hiện tại
var userInfo = await authService.GetMyInfoAsync();

// Đổi mật khẩu
var changePasswordRequest = new ChangePasswordRequest
{
    OldPassword = "OldPassword123!",
    NewPassword = "NewPassword123!"
};
// Cần implement method trong AuthService

// Quên mật khẩu
await authService.ResendVerificationAsync("user@example.com");
```

### 6.3 AdminService

Service quản lý các chức năng admin.

**Ví dụ sử dụng:**

```csharp
var adminService = new AdminService();

// Quản lý Faculty
var faculty = await adminService.CreateFacultyAsync(new CreateFacultyRequest
{
    Name = "Công nghệ thông tin",
    ShortName = "CNTT",
    Description = "Khoa CNTT"
});

var faculties = await adminService.GetFacultiesAsync();
var facultyDetail = await adminService.GetFacultyByIdAsync(1);

// Quản lý Major
var major = await adminService.CreateMajorAsync(new CreateMajorRequest
{
    Name = "Khoa học máy tính",
    FacultyId = 1,
    Code = "CS"
});

var majors = await adminService.GetMajorsAsync();

// Quản lý Batch
var batch = await adminService.CreateBatchAsync(new CreateBatchRequest
{
    Name = "K17",
    GraduationYear = 2023,
    StartYear = 2019,
    Description = "Khóa 17"
});

var batches = await adminService.GetBatchesAsync();

// Quản lý Users
var users = await adminService.GetUsersAsync(pageNumber: 1, pageSize: 20);
var userDetail = await adminService.GetUserByIdAsync(1);

// Cập nhật role
var roleUpdate = await adminService.UpdateUserRoleAsync(userId: 1, new UpdateUserRoleRequest
{
    Role = "Admin"
});

// Kích hoạt/vô hiệu hóa user
var statusUpdate = await adminService.UpdateUserStatusAsync(userId: 1, new UpdateUserStatusRequest
{
    IsActive = true
});
```

### 6.4 AlumniService

Service quản lý thông tin cựu sinh viên.

**Ví dụ sử dụng:**

```csharp
var alumniService = new AlumniService();

// Lấy profile của mình
var myProfile = await alumniService.GetMyProfileAsync();

if (myProfile != null)
{
    Console.WriteLine($"Họ tên: {myProfile.FullName}");
    Console.WriteLine($"MSSV: {myProfile.StudentId}");
    Console.WriteLine($"Công ty: {myProfile.Company}");
}

// Cập nhật profile
var updateProfile = await alumniService.UpdateMyProfileAsync(new UpdateAlumniProfileRequest
{
    CurrentPosition = "Senior Developer",
    Company = "ABC Corp",
    CompanyIndustry = "Technology",
    City = "Ho Chi Minh",
    Country = "Vietnam",
    Bio = "Experienced developer with 5 years...",
    LinkedinUrl = "https://linkedin.com/in/...",
    FacebookUrl = "https://facebook.com/..."
});

// Thay đổi quyền riêng tư
var privacyUpdate = await alumniService.TogglePrivacyAsync(isPublic: true);

// Tìm kiếm cựu sinh viên
var alumniList = await alumniService.GetAlumniListAsync(
    pageNumber: 1,
    pageSize: 10,
    city: "Ho Chi Minh",
    facultyName: "CNTT",
    graduationYear: 2023
);

if (alumniList != null)
{
    foreach (var alumni in alumniList.Items)
    {
        Console.WriteLine($"{alumni.FullName} - {alumni.Company}");
    }
}

// Xem chi tiết cựu sinh viên
var alumniDetail = await alumniService.GetAlumniByIdAsync(5);
```

### 6.5 EventService

Service quản lý sự kiện.

**Ví dụ sử dụng:**

```csharp
var eventService = new EventService();

// Tạo sự kiện mới (Admin)
var newEvent = await eventService.CreateEventAsync(new CreateEventRequest
{
    Title = "Workshop AI & Machine Learning",
    Description = "Hội thảo về AI và ML cho cựu sinh viên",
    EventDate = DateTime.Now.AddDays(30),
    Location = "Hội trường A - Tầng 5",
    IsOnline = false,
    MeetLink = null,
    MaxParticipants = 100,
    ThumbnailUrl = "https://example.com/thumbnail.jpg"
});

// Lấy danh sách sự kiện
var events = await eventService.GetEventsAsync(
    pageNumber: 1,
    pageSize: 10,
    keyword: "workshop"
);

if (events != null)
{
    foreach (var evt in events.Items)
    {
        Console.WriteLine($"{evt.Title} - {evt.EventDate:dd/MM/yyyy}");
        Console.WriteLine($"Đã đăng ký: {evt.RegisteredCount}/{evt.MaxParticipants}");
    }
}

// Lấy chi tiết sự kiện
var eventDetail = await eventService.GetEventByIdAsync(1);

// Cập nhật sự kiện (Admin)
var updatedEvent = await eventService.UpdateEventAsync(1, new UpdateEventRequest
{
    Title = "Workshop AI - Updated",
    Description = "Mô tả đã cập nhật",
    EventDate = DateTime.Now.AddDays(35),
    Location = "Hội trường B",
    IsOnline = true,
    MeetLink = "https://meet.google.com/xxx-yyyy-zzz",
    MaxParticipants = 150
});

// Xóa sự kiện (Admin)
var deleteResult = await eventService.DeleteEventAsync(1);

// Đăng ký tham gia sự kiện
// Cần implement method trong EventService
// await eventService.RegisterEventAsync(eventId: 1);

// Hủy đăng ký
// await eventService.CancelRegistrationAsync(eventId: 1);

// Xem sự kiện đã đăng ký
// var myEvents = await eventService.GetMyRegistrationsAsync();
```

### 6.6 Ví dụ tích hợp trong WPF View

**Login.xaml.cs:**

```csharp
public partial class Login : Window
{
    private readonly AuthService _authService;

    public Login()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void btnLogin_Click(object sender, RoutedEventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Password.Trim();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            return;
        }

        try
        {
            var request = new LoginRequest { Email = email, Password = password };
            var response = await _authService.LoginAsync(request);

            if (response.Success)
            {
                // Lưu token
                BaseApiService.SetAuthToken(response.Token);

                // Chuyển màn hình theo role
                if (response.Role == "Admin")
                {
                    var adminWindow = new AdminWindow();
                    adminWindow.Show();
                }
                else
                {
                    var studentWindow = new StudentWindow();
                    studentWindow.Show();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show(response.Message, "Lỗi đăng nhập");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
        }
    }
}
```

**StudentProfile.xaml.cs:**

```csharp
public partial class StudentProfile : Window
{
    private readonly AlumniService _alumniService;

    public StudentProfile()
    {
        InitializeComponent();
        _alumniService = new AlumniService();
        LoadProfile();
    }

    private async void LoadProfile()
    {
        try
        {
            var profile = await _alumniService.GetMyProfileAsync();

            if (profile != null)
            {
                txtFullName.Text = profile.FullName;
                txtStudentId.Text = profile.StudentId;
                txtEmail.Text = profile.Email;
                txtFaculty.Text = profile.FacultyName;
                txtMajor.Text = profile.MajorName;
                txtGraduationYear.Text = profile.GraduationYear.ToString();
                txtPosition.Text = profile.CurrentPosition ?? "";
                txtCompany.Text = profile.Company ?? "";
                txtCity.Text = profile.City ?? "";
                chkPublic.IsChecked = profile.IsPublic;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải profile: {ex.Message}");
        }
    }

    private async void btnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var request = new UpdateAlumniProfileRequest
            {
                CurrentPosition = txtPosition.Text,
                Company = txtCompany.Text,
                City = txtCity.Text,
                Bio = txtBio.Text
            };

            var result = await _alumniService.UpdateMyProfileAsync(request);

            if (result != null)
            {
                MessageBox.Show("Cập nhật thành công!");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}");
        }
    }
}
```

---

## 7. XỬ LÝ AUTHENTICATION

### 7.1 Luồng xác thực JWT

```
1. User đăng nhập → POST /api/auth/login
2. Server xác thực → Trả về JWT token
3. Client lưu token → BaseApiService.SetAuthToken(token)
4. Mọi request sau → Gửi kèm Header: Authorization: Bearer {token}
5. Server verify token → Cho phép/từ chối request
```

### 7.2 Cách HttpClient tự động gửi token

Trong `BaseApiService.cs`:

```csharp
public BaseApiService()
{
    _httpClient = new HttpClient
    {
        BaseAddress = new Uri(ApiConfig.BaseUrl)
    };

    // Tự động thêm token vào header nếu có
    if (!string.IsNullOrEmpty(_authToken))
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _authToken);
    }
}
```

## 8. XỬ LÝ LỖI VÀ RESPONSE

### 8.1 Cấu trúc ApiResponse

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
}
```

### 8.2 Các loại lỗi thường gặp

**400 Bad Request - Dữ liệu không hợp lệ**

```csharp
{
    "success": false,
    "message": "Validation failed",
    "errors": [
        "Email is required",
        "Password must be at least 6 characters"
    ]
}
```

**401 Unauthorized - Chưa đăng nhập hoặc token hết hạn**

```csharp
{
    "success": false,
    "message": "Unauthorized",
    "errors": ["Invalid or expired token"]
}
```

**403 Forbidden - Không có quyền**

```csharp
{
    "success": false,
    "message": "Tài khoản của bạn đang chờ duyệt",
    "errors": ["403 Forbidden: Pending user restriction"]
}
```

**404 Not Found - Không tìm thấy**

```csharp
{
    "success": false,
    "message": "Resource not found",
    "errors": ["User with ID 999 not found"]
}
```

**500 Internal Server Error - Lỗi server**

```csharp
{
    "success": false,
    "message": "Internal server error",
    "errors": ["An unexpected error occurred"]
}
```

### 8.3 Xử lý lỗi trong BaseApiService

```csharp
protected async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? data = null)
{
    try
    {
        var json = data != null ? JsonSerializer.Serialize(data) : string.Empty;
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(endpoint, content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result ?? new ApiResponse<T> { Success = false, Message = "Invalid response" };
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = "Tài khoản của bạn đang chờ duyệt",
                Errors = new List<string> { "403 Forbidden" }
            };
        }
        else
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = $"Error: {response.StatusCode}",
                Errors = new List<string> { responseContent }
            };
        }
    }
    catch (HttpRequestException ex)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = "Không thể kết nối đến server",
            Errors = new List<string> { ex.Message }
        };
    }
    catch (Exception ex)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = "Đã xảy ra lỗi",
            Errors = new List<string> { ex.Message }
        };
    }
}
```

### 8.4 Xử lý lỗi trong View

```csharp
private async void btnSubmit_Click(object sender, RoutedEventArgs e)
{
    try
    {
        var response = await _service.SomeMethodAsync(request);

        if (response.Success)
        {
            MessageBox.Show("Thành công!", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            // Hiển thị message chính
            var errorMessage = response.Message;

            // Nếu có errors chi tiết, hiển thị thêm
            if (response.Errors != null && response.Errors.Any())
            {
                errorMessage += "\n\nChi tiết:\n" + string.Join("\n", response.Errors);
            }

            MessageBox.Show(errorMessage, "Lỗi",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    catch (HttpRequestException)
    {
        MessageBox.Show(
            "Không thể kết nối đến server. Vui lòng kiểm tra:\n" +
            "1. Backend API đã chạy chưa?\n" +
            "2. Địa chỉ API có đúng không?\n" +
            $"3. Đang kết nối tới: {ApiConfig.BaseUrl}",
            "Lỗi kết nối",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi",
            MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
```

---

## 9. KIỂM TRA KẾT NỐI

### 9.1 Kiểm tra Backend đang chạy

**Phương pháp 1: Sử dụng trình duyệt**

- Mở trình duyệt
- Truy cập: `http://localhost:5083/swagger`
- Nếu hiện Swagger UI → Backend đang chạy

**Phương pháp 2: Sử dụng curl/Postman**

```bash
# Kiểm tra health
curl http://localhost:5083/api/health

# Test login endpoint
curl -X POST http://localhost:5083/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"test@example.com\",\"password\":\"password\"}"
```

**Phương pháp 3: Trong code C#**

```csharp
private async Task<bool> CheckApiConnection()
{
    try
    {
        using var client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(5);

        var response = await client.GetAsync($"{ApiConfig.BaseUrl}/api/health");
        return response.IsSuccessStatusCode;
    }
    catch
    {
        return false;
    }
}

// Sử dụng
private async void Window_Loaded(object sender, RoutedEventArgs e)
{
    var isConnected = await CheckApiConnection();

    if (!isConnected)
    {
        MessageBox.Show(
            $"Không thể kết nối đến API tại {ApiConfig.BaseUrl}\n" +
            "Vui lòng kiểm tra Backend đã chạy chưa!",
            "Lỗi kết nối",
            MessageBoxButton.OK,
            MessageBoxImage.Warning
        );
    }
}
```

### 9.2 Debug và Log

**Bật debug log trong BaseApiService:**

```csharp
protected async Task<T?> GetDirectAsync<T>(string endpoint) where T : class
{
    try
    {
        Debug.WriteLine($"[API] GET {ApiConfig.BaseUrl}{endpoint}");
        Debug.WriteLine($"[API] Token: {(_authToken != null ? "Present" : "Missing")}");

        var response = await _httpClient.GetAsync(endpoint);
        var content = await response.Content.ReadAsStringAsync();

        Debug.WriteLine($"[API] Status: {response.StatusCode}");
        Debug.WriteLine($"[API] Response: {content.Substring(0, Math.Min(500, content.Length))}");

        // Xử lý response...
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"[API] Exception: {ex.Message}");
        Debug.WriteLine($"[API] StackTrace: {ex.StackTrace}");
        throw;
    }
}
```

**Xem debug log trong Visual Studio:**

- View → Output → Show output from: Debug

### 9.3 Test các endpoint

**Tạo window test trong WPF:**

```csharp
public partial class ApiTestWindow : Window
{
    private readonly AuthService _authService;

    public ApiTestWindow()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void btnTestConnection_Click(object sender, RoutedEventArgs e)
    {
        txtResult.Text = "Testing connection...\n";

        try
        {
            using var client = new HttpClient();
            var response = await client.GetAsync($"{ApiConfig.BaseUrl}/swagger/index.html");

            if (response.IsSuccessStatusCode)
            {
                txtResult.Text += "✓ Backend API is running\n";
                txtResult.Text += $"✓ Connected to: {ApiConfig.BaseUrl}\n";
            }
            else
            {
                txtResult.Text += $"✗ Backend returned: {response.StatusCode}\n";
            }
        }
        catch (Exception ex)
        {
            txtResult.Text += $"✗ Connection failed: {ex.Message}\n";
        }
    }

    private async void btnTestLogin_Click(object sender, RoutedEventArgs e)
    {
        txtResult.Text = "Testing login...\n";

        var request = new LoginRequest
        {
            Email = "admin@example.com",
            Password = "Admin123!"
        };

        var response = await _authService.LoginAsync(request);

        txtResult.Text += $"Success: {response.Success}\n";
        txtResult.Text += $"Message: {response.Message}\n";

        if (response.Success)
        {
            txtResult.Text += $"Token: {response.Token.Substring(0, 50)}...\n";
            txtResult.Text += $"Role: {response.Role}\n";
        }
    }
}
```
