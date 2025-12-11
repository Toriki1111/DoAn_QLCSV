using System.Text.Json.Serialization;

namespace DoAn_QLCSV.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public int UserId { get; set; }
    }

    public class VerifyEmailRequest
    {
        public string Token { get; set; } = string.Empty;
    }

    public class VerifyEmailResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool ProfileCompleted { get; set; }
    }

    public class UserProfileResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool EmailVerified { get; set; }
        public object? Profile { get; set; }
    }

    public class CreateFacultyRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? ShortName { get; set; }
        public string? Description { get; set; }
    }

    public class FacultyResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ShortName { get; set; }
        public string? Description { get; set; }
    }

    public class CreateMajorRequest
    {
        public string Name { get; set; } = string.Empty;
        public int FacultyId { get; set; }
        public string? Code { get; set; }
    }


    public class MajorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
    }

    public class CreateBatchRequest
    {
        public string Name { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public int? StartYear { get; set; }
        public string? Description { get; set; }
    }


    public class BatchResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public int? StartYear { get; set; }
        public string? Description { get; set; }
    }


    public class CompleteProfileRequest
    {
        [JsonPropertyName("studentId")]
        public string StudentId { get; set; } = string.Empty;

        [JsonPropertyName("graduationYear")]
        public int GraduationYear { get; set; }

        [JsonPropertyName("facultyId")]
        public int FacultyId { get; set; }

        [JsonPropertyName("majorId")]
        public int MajorId { get; set; }
    }


    public class CompleteProfileResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class UserListResponse
    {
        public List<UserListItem> Items { get; set; } = new List<UserListItem>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class UserListItem
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool EmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }


    public class UserDetailResponse
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool EmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public UserProfileInfo? Profile { get; set; }
    }

    public class UserProfileInfo
    {
        public string StudentId { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string MajorName { get; set; } = string.Empty;
    }


    public class UpdateUserRoleRequest
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;
    }


    public class UpdateUserRoleResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }





    public class AlumniProfileResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public int MajorId { get; set; }
        public string MajorName { get; set; } = string.Empty;
        public string? CurrentPosition { get; set; }
        public string? Company { get; set; }
        public string? CompanyIndustry { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Bio { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }


    public class UpdateAlumniProfileRequest
    {
        [JsonPropertyName("currentPosition")]
        public string? CurrentPosition { get; set; }

        [JsonPropertyName("company")]
        public string? Company { get; set; }

        [JsonPropertyName("companyIndustry")]
        public string? CompanyIndustry { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("bio")]
        public string? Bio { get; set; }

        [JsonPropertyName("linkedinUrl")]
        public string? LinkedinUrl { get; set; }

        [JsonPropertyName("facebookUrl")]
        public string? FacebookUrl { get; set; }
    }


    public class TogglePrivacyRequest
    {
        [JsonPropertyName("isPublic")]
        public bool IsPublic { get; set; }
    }


    public class TogglePrivacyResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsPublic { get; set; }
    }


    public class AlumniListResponse
    {
        public List<AlumniListItem> Items { get; set; } = new List<AlumniListItem>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class AlumniListItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public int MajorId { get; set; }
        public string MajorName { get; set; } = string.Empty;
        public string? CurrentPosition { get; set; }
        public string? Company { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsPublic { get; set; }
    }


    public class AlumniDetailResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string MajorName { get; set; } = string.Empty;
        public string? CurrentPosition { get; set; }
        public string? Company { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Linkedin { get; set; }
    }




    public class CreateEventRequest
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; }

        [JsonPropertyName("meetLink")]
        public string? MeetLink { get; set; }

        [JsonPropertyName("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }

        [JsonPropertyName("maxParticipants")]
        public int? MaxParticipants { get; set; }
    }


    public class EventResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? Location { get; set; }
        public bool IsOnline { get; set; }
        public string? MeetLink { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? MaxParticipants { get; set; }
        public int RegisteredCount { get; set; }
        public string? MyRegistrationStatus { get; set; }
    }


    public class EventListResponse
    {
        public List<EventListItem> Items { get; set; } = new List<EventListItem>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class EventListItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? Location { get; set; }
        public bool IsOnline { get; set; }
        public string? MeetLink { get; set; }
        public int? MaxParticipants { get; set; }
        public int RegisteredCount { get; set; }
    }


    public class UpdateEventRequest
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; }

        [JsonPropertyName("meetLink")]
        public string? MeetLink { get; set; }

        [JsonPropertyName("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }

        [JsonPropertyName("maxParticipants")]
        public int? MaxParticipants { get; set; }
    }




    public class EventRegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }


    public class MyEventRegistration
    {
        [JsonPropertyName("eventId")]
        public int EventId { get; set; }

        [JsonPropertyName("eventTitle")]
        public string EventTitle { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; }

        [JsonPropertyName("meetLink")]
        public string? MeetLink { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("registeredAt")]
        public DateTime RegisteredAt { get; set; }
    }


    public class CancelRegistrationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class UpdateUserStatusRequest
    {
        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
    }


    public class UpdateUserStatusResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class ResendVerificationRequest
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
    }


    public class ResendVerificationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }


    public class ForgotPasswordRequest
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
    }


    public class ForgotPasswordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }


    public class ResetPasswordRequest
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        [JsonPropertyName("newPassword")]
        public string NewPassword { get; set; } = string.Empty;
    }


    public class ResetPasswordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class ChangePasswordRequest
    {
        [JsonPropertyName("oldPassword")]
        public string OldPassword { get; set; } = string.Empty;

        [JsonPropertyName("newPassword")]
        public string NewPassword { get; set; } = string.Empty;
    }


    public class ChangePasswordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class LogoutResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }




    public class DeleteEventResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}