namespace DoAn_QLCSV.Models
{
    public class ApiConfig
    {
        
        public static string BaseUrl { get; set; } = "http://localhost:5083";

        
        public static class Endpoints
        {
            
            public const string Register = "/api/auth/register";
            public const string VerifyEmail = "/api/auth/verify-email";
            public const string Login = "/api/auth/login";
            public const string Me = "/api/auth/me";
            public const string CompleteProfile = "/api/auth/complete-profile";

            
            public const string Faculties = "/api/faculties";
            public const string FacultyById = "/api/faculties/{0}";
            public const string Majors = "/api/majors";
            public const string MajorById = "/api/majors/{0}";
            public const string Batches = "/api/batches";
            public const string BatchById = "/api/batches/{0}";

            
            public const string Users = "/api/users";
            public const string UserById = "/api/users/{0}";
            public const string UserRole = "/api/users/{0}/role";

            
            public const string AlumniMe = "/api/alumni/me";
            public const string AlumniMePrivacy = "/api/alumni/me/privacy";
            public const string Alumni = "/api/alumni";
            public const string AlumniById = "/api/alumni/{0}";

            
            public const string Events = "/api/events";
            public const string EventById = "/api/events/{0}";

            
            public const string EventRegister = "/api/events/{0}/register";
            public const string EventUnregister = "/api/events/{0}/cancel";
            public const string MyEvents = "/api/events/my-registrations";

            
            public const string UserStatus = "/api/users/{0}/status";

            
            public const string ResendVerification = "/api/auth/resend-verification";
            public const string ForgotPassword = "/api/auth/forgot-password";
            public const string ResetPassword = "/api/auth/reset-password";
            public const string ChangePassword = "/api/auth/change-password";

            
            public const string Logout = "/api/auth/logout";

            
            public const string AlumniProfile = "/api/alumni/profile";
            public const string ResetPasswordUser = "/api/users/{0}/reset-password";
            public const string MajorsByFaculty = "/api/faculties/{0}/majors";
            public const string Statistics = "/api/statistics";
        }
    }
}
