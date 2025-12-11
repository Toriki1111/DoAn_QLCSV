using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Services
{
    public class EventDTO
    {
        public long EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public int RegisteredCount { get; set; }
        public int MaxParticipants { get; set; }
        public bool IsOnline { get; set; }
        public string? MeetLink { get; set; }
    }

    public class EventService : BaseApiService
    {
        public async Task<EventResponse?> CreateEventAsync(CreateEventRequest request)
        {
            try
            {
                Debug.WriteLine($"[EventService] Creating event: {request.Title}");
                Debug.WriteLine($"[EventService] IsOnline: {request.IsOnline}, Date: {request.EventDate}");

                var response = await PostDirectAsync<EventResponse>(ApiConfig.Endpoints.Events, request);

                if (response != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Event created - ID: {response.Id}");
                    return response;
                }

                Debug.WriteLine($"[EventService] ❌ Failed to create event");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception creating event: {ex.Message}");
                throw;
            }
        }

        public async Task<EventListResponse?> GetEventsAsync(int pageNumber = 1, int pageSize = 10, string? keyword = null)
        {
            try
            {
                var queryParams = new List<string>
                {
                    $"pageNumber={pageNumber}",
                    $"pageSize={pageSize}"
                };

                if (!string.IsNullOrEmpty(keyword))
                    queryParams.Add($"keyword={Uri.EscapeDataString(keyword)}");

                var endpoint = $"{ApiConfig.Endpoints.Events}?{string.Join("&", queryParams)}";
                Debug.WriteLine($"[EventService] Getting events: {endpoint}");

                var response = await GetDirectAsync<EventListResponse>(endpoint);

                if (response != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Got {response.Items.Count} events from {response.TotalCount} total");
                    return response;
                }

                Debug.WriteLine($"[EventService] ❌ Failed to get events");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception getting events: {ex.Message}");
                throw;
            }
        }

        public async Task<EventResponse?> GetEventByIdAsync(int id)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.EventById, id);
                Debug.WriteLine($"[EventService] Getting event ID: {id}");

                var response = await GetDirectAsync<EventResponse>(endpoint);

                if (response != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Got event: {response.Title}");
                    return response;
                }

                Debug.WriteLine($"[EventService] ❌ Failed to get event");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception getting event: {ex.Message}");
                throw;
            }
        }

        public async Task<EventResponse?> UpdateEventAsync(int id, UpdateEventRequest request)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.EventById, id);
                Debug.WriteLine($"[EventService] Updating event ID: {id}");
                Debug.WriteLine($"[EventService] New title: {request.Title}");

                var response = await PutDirectAsync<EventResponse>(endpoint, request);

                if (response != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Event updated");
                    return response;
                }

                Debug.WriteLine($"[EventService] ❌ Failed to update event");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception updating event: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            try
            {
                Debug.WriteLine($"[EventService] Deleting event ID: {id}");

                var endpoint = string.Format(ApiConfig.Endpoints.EventById, id);
                var response = await DeleteDirectAsync<DeleteEventResponse>(endpoint);

                if (response != null && response.Success)
                {
                    Debug.WriteLine($"[EventService] ✅ Event deleted: {response.Message}");
                    return true;
                }

                Debug.WriteLine($"[EventService] ❌ Failed to delete event: {response?.Message ?? "No response"}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception deleting event: {ex.Message}");
                return false;
            }
        }

        public async Task<EventRegisterResponse?> RegisterEventAsync(int eventId)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.EventRegister, eventId);
                Debug.WriteLine($"[EventService] Registering for event ID: {eventId}");
                Debug.WriteLine($"[EventService] POST {endpoint}");

                var result = await PostDirectAsync<EventRegisterResponse>(endpoint);

                if (result != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Registration response - Success: {result.Success}, Status: {result.Status}");
                }
                else
                {
                    Debug.WriteLine($"[EventService] ❌ Registration failed - null response");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception registering for event: {ex.Message}");
                throw;
            }
        }

        public async Task<List<MyEventRegistration>?> GetMyEventRegistrationsAsync()
        {
            try
            {
                Debug.WriteLine($"[EventService] Getting my event registrations");
                Debug.WriteLine($"[EventService] GET {ApiConfig.Endpoints.MyEvents}");

                var result = await GetDirectAsync<List<MyEventRegistration>>(ApiConfig.Endpoints.MyEvents);

                if (result != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Retrieved {result.Count} registrations");
                }
                else
                {
                    Debug.WriteLine($"[EventService] ❌ No registrations found");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception getting my registrations: {ex.Message}");
                throw;
            }
        }

        public async Task<CancelRegistrationResponse?> CancelEventRegistrationAsync(int eventId)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.EventUnregister, eventId);
                Debug.WriteLine($"[EventService] Canceling registration for event ID: {eventId}");
                Debug.WriteLine($"[EventService] POST {endpoint}");

                var result = await PostDirectAsync<CancelRegistrationResponse>(endpoint);

                if (result != null)
                {
                    Debug.WriteLine($"[EventService] ✅ Cancel response - Success: {result.Success}, Message: {result.Message}");
                }
                else
                {
                    Debug.WriteLine($"[EventService] ❌ Cancel failed - null response");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventService] Exception canceling registration: {ex.Message}");
                throw;
            }
        }

    }
}
