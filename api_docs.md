# PokeClone API Documentation

## Table of Contents
1. [Overview](#overview)
2. [Authentication](#authentication)
3. [API Endpoints](#api-endpoints)
   - [User Authentication](#user-authentication)
   - [Captures](#captures)
   - [Animals](#animals)
   - [Captured Animals](#captured-animals)
4. [Unity Integration Guide](#unity-integration-guide)
5. [Data Models](#data-models)
6. [Error Handling](#error-handling)

## Overview

PokeClone is a Rails API that allows users to capture photos of real animals and have them identified using AI vision, then stored as collectible creatures similar to Pokemon. The API uses JWT authentication and provides RESTful endpoints for managing captures, animals, and user collections.

**Base URL**: `http://localhost:3000/api`

**Content-Type**: `application/json`

## Authentication

The API uses JWT (JSON Web Token) authentication via Devise. Tokens expire after 24 hours.

### Token Management
- Include the JWT token in the `Authorization` header: `Bearer YOUR_JWT_TOKEN`
- Tokens are returned upon successful login/signup
- Tokens expire after 24 hours

## API Endpoints

### User Authentication

#### Sign Up (Register)
```
POST /api/signup
```

**Request Body:**
```json
{
  "user": {
    "email": "user@example.com",
    "password": "password123",
    "password_confirmation": "password123"
  }
}
```

**Success Response (200 OK):**
```json
{
  "message": "Signed up successfully.",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "created_at": "2025-01-27T10:30:00Z"
  }
}
```

**Headers Returned:**
- `Authorization`: `Bearer JWT_TOKEN_HERE`

#### Sign In (Login)
```
POST /api/login
```

**Request Body:**
```json
{
  "user": {
    "email": "user@example.com",
    "password": "password123"
  }
}
```

**Success Response (200 OK):**
```json
{
  "message": "Logged in successfully.",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "created_at": "2025-01-27T10:30:00Z"
  }
}
```

**Headers Returned:**
- `Authorization`: `Bearer JWT_TOKEN_HERE`

#### Sign Out (Logout)
```
DELETE /api/logout
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "message": "Logged out successfully."
}
```

### Captures

Captures represent photos taken by users that may contain animals to be identified and collected.

#### List All Captures
```
GET /api/captures
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "captures": [
    {
      "id": 1,
      "title": "Park Adventure",
      "description": "Found this creature!",
      "latitude": 37.7749,
      "longitude": -122.4194,
      "captured_at": "2025-01-27T10:30:00Z",
      "created_at": "2025-01-27T10:30:00Z",
      "photo_url": "http://localhost:3000/rails/active_storage/blobs/...",
      "photo_metadata": {
        "filename": "capture.jpg",
        "content_type": "image/jpeg",
        "byte_size": 102400
      },
      "captured_animal": {
        "id": 1,
        "display_name": "Sparky",
        "level": 5,
        "is_shiny": false,
        "nature": "brave",
        "hp_current": 25,
        "hp_max": 25,
        "animal": {
          "id": 1,
          "name": "Pigeon",
          "species_type": "flying",
          "rarity": "common"
        }
      }
    }
  ]
}
```

#### Get Single Capture
```
GET /api/captures/:id
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "capture": {
    "id": 1,
    "title": "Park Adventure",
    "description": "Found this creature!",
    "latitude": 37.7749,
    "longitude": -122.4194,
    "captured_at": "2025-01-27T10:30:00Z",
    "created_at": "2025-01-27T10:30:00Z",
    "photo_url": "http://localhost:3000/rails/active_storage/blobs/...",
    "photo_metadata": {
      "filename": "capture.jpg",
      "content_type": "image/jpeg",
      "byte_size": 102400
    },
    "captured_animal": { ... }
  }
}
```

#### Create Capture (Upload Photo)
```
POST /api/captures
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`
- `Content-Type`: `multipart/form-data` (for file upload)

**Request Body (Form Data):**
- `photo`: (file) The image file to upload
- `title`: (string, optional) Title for the capture
- `description`: (string, optional) Description of the capture
- `latitude`: (float, optional) GPS latitude
- `longitude`: (float, optional) GPS longitude
- `captured_at`: (datetime, optional) When the photo was taken

**Success Response (201 Created):**
```json
{
  "message": "Capture created successfully",
  "capture": {
    "id": 2,
    "title": "Forest Find",
    "description": "Spotted near the trail",
    "latitude": 37.7749,
    "longitude": -122.4194,
    "captured_at": "2025-01-27T14:30:00Z",
    "created_at": "2025-01-27T14:30:00Z",
    "photo_url": "http://localhost:3000/rails/active_storage/blobs/...",
    "photo_metadata": { ... },
    "captured_animal": null
  }
}
```

**Note:** The `captured_animal` will be `null` initially. A background job processes the image to identify and create the animal.

#### Update Capture
```
PATCH /api/captures/:id
PUT /api/captures/:id
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Request Body:**
```json
{
  "title": "Updated Title",
  "description": "Updated description"
}
```

**Success Response (200 OK):**
```json
{
  "message": "Capture updated successfully",
  "capture": { ... }
}
```

#### Delete Capture
```
DELETE /api/captures/:id
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "message": "Capture deleted successfully"
}
```

### Animals

Animals represent the base species/creatures that can be captured.

#### List All Animals
```
GET /api/animals
```

**Optional Query Parameters:**
- `rarity`: Filter by rarity (common, uncommon, rare, legendary)
- `type`: Filter by species type
- `starters_only`: Set to "true" to only show starter animals

**Headers Required:** None (public endpoint)

**Success Response (200 OK):**
```json
{
  "animals": [
    {
      "id": 1,
      "name": "Pigeon",
      "latin_name": "Columba livia",
      "description": "Common city bird",
      "species_type": "flying",
      "secondary_type": null,
      "rarity": "common",
      "base_experience": 50,
      "height": 0.3,
      "weight": 0.3,
      "is_default": false,
      "hp_base": 40,
      "attack_base": 45,
      "defense_base": 40,
      "special_attack_base": 35,
      "special_defense_base": 35,
      "speed_base": 56,
      "evolves_from": null
    }
  ],
  "total": 150
}
```

#### Get Single Animal
```
GET /api/animals/:id
```

**Headers Required:** None (public endpoint)

**Success Response (200 OK):**
```json
{
  "id": 1,
  "name": "Pigeon",
  "latin_name": "Columba livia",
  "description": "Common city bird",
  "species_type": "flying",
  "secondary_type": null,
  "rarity": "common",
  "base_experience": 50,
  "height": 0.3,
  "weight": 0.3,
  "is_default": false,
  "hp_base": 40,
  "attack_base": 45,
  "defense_base": 40,
  "special_attack_base": 35,
  "special_defense_base": 35,
  "speed_base": 56,
  "evolves_from": null
}
```

### Captured Animals

Captured animals are specific instances of animals owned by users.

#### List User's Captured Animals
```
GET /api/captured_animals
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Optional Query Parameters:**
- `shiny_only`: Set to "true" to only show shiny animals
- `min_level`: Minimum level filter (integer)
- `rarity`: Filter by rarity

**Success Response (200 OK):**
```json
{
  "captured_animals": [
    {
      "id": 1,
      "nickname": "Sparky",
      "level": 5,
      "experience_points": 125,
      "is_shiny": false,
      "nature": "brave",
      "hp_current": 25,
      "hp_max": 25,
      "attack": 18,
      "defense": 16,
      "special_attack": 14,
      "special_defense": 14,
      "speed": 22,
      "display_name": "Sparky",
      "animal": {
        "id": 1,
        "name": "Pigeon",
        "latin_name": "Columba livia",
        "description": "Common city bird",
        "species_type": "flying",
        "secondary_type": null,
        "rarity": "common",
        "base_experience": 50,
        "height": 3,
        "weight": 30,
        "is_default": false,
        "hp_base": 40,
        "attack_base": 45,
        "defense_base": 40,
        "special_attack_base": 35,
        "special_defense_base": 35,
        "speed_base": 56
      },
      "user": {
        "id": 1,
        "email": "user@example.com"
      },
      "capture": {
        "id": 1,
        "title": "Park Adventure",
        "description": "Found this creature!",
        "captured_at": "2025-01-27T10:30:00Z",
        "photo_url": "http://localhost:3000/rails/active_storage/blobs/...",
        "photo_metadata": {
          "filename": "pigeon.jpg",
          "content_type": "image/jpeg",
          "byte_size": 102400
        }
      }
    }
  ],
  "total": 10,
  "shiny_count": 1
}
```

#### Get Single Captured Animal
```
GET /api/captured_animals/:id
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "id": 1,
  "nickname": "Sparky",
  "level": 5,
  "experience_points": 125,
  "is_shiny": false,
  "nature": "brave",
  "hp_current": 25,
  "hp_max": 25,
  "attack": 18,
  "defense": 16,
  "special_attack": 14,
  "special_defense": 14,
  "speed": 22,
  "display_name": "Sparky",
  "animal": {
    "id": 1,
    "name": "Pigeon",
    "latin_name": "Columba livia",
    "description": "Common city bird",
    "species_type": "flying",
    "secondary_type": null,
    "rarity": "common",
    "base_experience": 50,
    "height": 3,
    "weight": 30,
    "is_default": false,
    "hp_base": 40,
    "attack_base": 45,
    "defense_base": 40,
    "special_attack_base": 35,
    "special_defense_base": 35,
    "speed_base": 56
  },
  "user": {
    "id": 1,
    "email": "user@example.com"
  },
  "capture": {
    "id": 1,
    "title": "Park Adventure",
    "description": "Found this creature!",
    "captured_at": "2025-01-27T10:30:00Z",
    "photo_url": "http://localhost:3000/rails/active_storage/blobs/...",
    "photo_metadata": {
      "filename": "pigeon.jpg",
      "content_type": "image/jpeg",
      "byte_size": 102400
    }
  }
}
```

#### Update Captured Animal
```
PATCH /api/captured_animals/:id
PUT /api/captured_animals/:id
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Request Body:**
```json
{
  "nickname": "New Name",
  "hp_current": 20
}
```

**Success Response (200 OK):**
```json
{
  "id": 1,
  "nickname": "New Name",
  "level": 5,
  "hp_current": 20,
  ...
}
```

#### Set Nickname
```
PATCH /api/captured_animals/:id/nickname
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Request Body:**
```json
{
  "nickname": "Fluffy"
}
```

**Success Response (200 OK):**
```json
{
  "message": "Nickname updated successfully",
  "captured_animal": { ... }
}
```

#### Level Up
```
PATCH /api/captured_animals/:id/level_up
```

**Headers Required:**
- `Authorization`: `Bearer YOUR_JWT_TOKEN`

**Success Response (200 OK):**
```json
{
  "message": "Fluffy leveled up to level 6!",
  "captured_animal": {
    "id": 1,
    "nickname": "Fluffy",
    "level": 6,
    "hp_current": 28,
    "hp_max": 28,
    ...
  }
}
```

**Error Response (422 Unprocessable Entity):**
```json
{
  "error": "Maximum level reached"
}
```

## Unity Integration Guide

### Setup and Configuration

1. **Base Configuration**
```csharp
public class ApiConfig
{
    public const string BASE_URL = "http://localhost:3000/api";
    public static string AuthToken { get; set; }
}
```

2. **HTTP Client Setup**
```csharp
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class ApiClient : MonoBehaviour
{
    private static ApiClient instance;
    public static ApiClient Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("ApiClient");
                instance = go.AddComponent<ApiClient>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }
}
```

### Authentication Example

```csharp
[System.Serializable]
public class LoginRequest
{
    public UserCredentials user;
}

[System.Serializable]
public class UserCredentials
{
    public string email;
    public string password;
}

[System.Serializable]
public class LoginResponse
{
    public string message;
    public UserData user;
}

[System.Serializable]
public class UserData
{
    public int id;
    public string email;
}

public IEnumerator Login(string email, string password, System.Action<bool> callback)
{
    LoginRequest loginData = new LoginRequest
    {
        user = new UserCredentials
        {
            email = email,
            password = password
        }
    };

    string jsonData = JsonUtility.ToJson(loginData);
    
    using (UnityWebRequest www = UnityWebRequest.Post(ApiConfig.BASE_URL + "/login", jsonData, "application/json"))
    {
        www.SetRequestHeader("Content-Type", "application/json");
        
        yield return www.SendWebRequest();
        
        if (www.result == UnityWebRequest.Result.Success)
        {
            // Extract JWT token from response headers
            string authHeader = www.GetResponseHeader("Authorization");
            if (!string.IsNullOrEmpty(authHeader))
            {
                // Remove "Bearer " prefix if present
                ApiConfig.AuthToken = authHeader.Replace("Bearer ", "");
                
                LoginResponse response = JsonUtility.FromJson<LoginResponse>(www.downloadHandler.text);
                Debug.Log("Login successful: " + response.message);
                callback?.Invoke(true);
            }
        }
        else
        {
            Debug.LogError("Login failed: " + www.error);
            Debug.LogError("Response: " + www.downloadHandler.text);
            callback?.Invoke(false);
        }
    }
}
```

### Uploading Captures (Photos)

```csharp
public IEnumerator UploadCapture(Texture2D photo, string title, string description, 
    float latitude, float longitude, System.Action<bool> callback)
{
    // Convert Texture2D to byte array
    byte[] photoBytes = photo.EncodeToPNG();
    
    // Create form data
    WWWForm form = new WWWForm();
    form.AddBinaryData("photo", photoBytes, "capture.png", "image/png");
    
    if (!string.IsNullOrEmpty(title))
        form.AddField("title", title);
    
    if (!string.IsNullOrEmpty(description))
        form.AddField("description", description);
    
    form.AddField("latitude", latitude.ToString());
    form.AddField("longitude", longitude.ToString());
    form.AddField("captured_at", System.DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"));
    
    using (UnityWebRequest www = UnityWebRequest.Post(ApiConfig.BASE_URL + "/captures", form))
    {
        www.SetRequestHeader("Authorization", "Bearer " + ApiConfig.AuthToken);
        
        yield return www.SendWebRequest();
        
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Capture uploaded successfully!");
            Debug.Log("Response: " + www.downloadHandler.text);
            callback?.Invoke(true);
        }
        else
        {
            Debug.LogError("Upload failed: " + www.error);
            callback?.Invoke(false);
        }
    }
}
```

### Fetching User's Captured Animals

```csharp
[System.Serializable]
public class CapturedAnimalsResponse
{
    public CapturedAnimal[] captured_animals;
    public int total;
    public int shiny_count;
}

[System.Serializable]
public class CapturedAnimal
{
    public int id;
    public string nickname;
    public int level;
    public int experience_points;
    public bool is_shiny;
    public string nature;
    public int hp_current;
    public int hp_max;
    public int attack;
    public int defense;
    public int special_attack;
    public int special_defense;
    public int speed;
    public string display_name;
    public Animal animal;
    public User user;
    public Capture capture;
}

[System.Serializable]
public class Animal
{
    public int id;
    public string name;
    public string latin_name;
    public string description;
    public string species_type;
    public string secondary_type;
    public string rarity;
    public int base_experience;
    public float height;
    public float weight;
    public bool is_default;
    public int hp_base;
    public int attack_base;
    public int defense_base;
    public int special_attack_base;
    public int special_defense_base;
    public int speed_base;
}

[System.Serializable]
public class User
{
    public int id;
    public string email;
}

[System.Serializable]
public class Capture
{
    public int id;
    public string title;
    public string description;
    public string captured_at;
    public string photo_url;
    public PhotoMetadata photo_metadata;
}

[System.Serializable]
public class PhotoMetadata
{
    public string filename;
    public string content_type;
    public int byte_size;
}

public IEnumerator GetCapturedAnimals(System.Action<CapturedAnimalsResponse> callback)
{
    using (UnityWebRequest www = UnityWebRequest.Get(ApiConfig.BASE_URL + "/captured_animals"))
    {
        www.SetRequestHeader("Authorization", "Bearer " + ApiConfig.AuthToken);
        www.SetRequestHeader("Content-Type", "application/json");
        
        yield return www.SendWebRequest();
        
        if (www.result == UnityWebRequest.Result.Success)
        {
            CapturedAnimalsResponse response = JsonUtility.FromJson<CapturedAnimalsResponse>(www.downloadHandler.text);
            callback?.Invoke(response);
        }
        else
        {
            Debug.LogError("Failed to get captured animals: " + www.error);
            callback?.Invoke(null);
        }
    }
}
```

### Level Up Animal

```csharp
public IEnumerator LevelUpAnimal(int capturedAnimalId, System.Action<bool> callback)
{
    string url = $"{ApiConfig.BASE_URL}/captured_animals/{capturedAnimalId}/level_up";
    
    using (UnityWebRequest www = UnityWebRequest.Post(url, "", "application/json"))
    {
        www.method = "PATCH";
        www.SetRequestHeader("Authorization", "Bearer " + ApiConfig.AuthToken);
        www.SetRequestHeader("Content-Type", "application/json");
        
        yield return www.SendWebRequest();
        
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Level up successful: " + www.downloadHandler.text);
            callback?.Invoke(true);
        }
        else
        {
            Debug.LogError("Level up failed: " + www.error);
            callback?.Invoke(false);
        }
    }
}
```

### Error Handling

```csharp
[System.Serializable]
public class ApiError
{
    public string error;
    public string message;
    public string[] errors;
}

private void HandleApiError(UnityWebRequest www)
{
    if (www.responseCode == 401)
    {
        Debug.LogError("Authentication failed. Please login again.");
        // Redirect to login screen
    }
    else if (www.responseCode == 404)
    {
        Debug.LogError("Resource not found.");
    }
    else if (www.responseCode == 422)
    {
        ApiError error = JsonUtility.FromJson<ApiError>(www.downloadHandler.text);
        if (error.errors != null)
        {
            foreach (string err in error.errors)
            {
                Debug.LogError("Validation error: " + err);
            }
        }
    }
    else
    {
        Debug.LogError($"API Error {www.responseCode}: {www.downloadHandler.text}");
    }
}
```

### Complete Unity Example Script

```csharp
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class PokeCloneApi : MonoBehaviour
{
    private string authToken;
    private const string BASE_URL = "http://localhost:3000/api";
    
    void Start()
    {
        StartCoroutine(LoginAndTest());
    }
    
    IEnumerator LoginAndTest()
    {
        // 1. Login
        yield return Login("user@example.com", "password123");
        
        // 2. Get captured animals
        yield return GetCapturedAnimals();
        
        // 3. Upload a capture (you'd get this from camera/screenshot)
        Texture2D testPhoto = new Texture2D(256, 256);
        yield return UploadCapture(testPhoto, "Test Capture", "Testing from Unity");
    }
    
    // ... Include all the methods from above examples ...
}
```

## Data Models

### Capture Model
- `id`: Integer
- `title`: String (optional, max 255 chars)
- `description`: String (optional, max 1000 chars)
- `photo`: File attachment (required)
- `latitude`: Float (optional)
- `longitude`: Float (optional)
- `captured_at`: DateTime
- `user_id`: Integer (foreign key)
- `captured_animal`: CapturedAnimal (optional, created after AI processing)

### Animal Model
- `id`: Integer
- `name`: String
- `latin_name`: String (unique)
- `description`: Text
- `species_type`: String (e.g., "flying", "water", "ground")
- `secondary_type`: String (optional)
- `rarity`: String (common, uncommon, rare, legendary)
- `base_experience`: Integer
- `height`: Float (in meters)
- `weight`: Float (in kg)
- `is_default`: Boolean (starter Pokémon)
- Base stats: `hp_base`, `attack_base`, `defense_base`, `special_attack_base`, `special_defense_base`, `speed_base`
- `evolves_from_id`: Integer (optional, foreign key)

### CapturedAnimal Model
- `id`: Integer
- `nickname`: String (optional)
- `level`: Integer (1-100)
- `experience_points`: Integer
- `is_shiny`: Boolean (1/4096 chance)
- `nature`: String (one of 25 natures)
- Current stats: `hp_current`, `hp_max`, `attack`, `defense`, `special_attack`, `special_defense`, `speed`
- `user_id`: Integer (foreign key)
- `animal_id`: Integer (foreign key)
- `capture_id`: Integer (optional, foreign key)

### Nature Effects
Natures available: hardy, lonely, brave, adamant, naughty, bold, docile, relaxed, impish, lax, timid, hasty, serious, jolly, naive, modest, mild, quiet, bashful, rash, calm, gentle, sassy, careful, quirky

Each nature affects stats differently in the standard Pokémon formula.

## Error Handling

### Standard Error Response Format
```json
{
  "error": "Error message",
  "errors": ["Array of validation errors"],
  "message": "Human-readable message"
}
```

### Common HTTP Status Codes
- `200 OK`: Request successful
- `201 Created`: Resource created successfully
- `401 Unauthorized`: Authentication required or token invalid
- `404 Not Found`: Resource not found
- `422 Unprocessable Entity`: Validation failed
- `500 Internal Server Error`: Server error

### JWT Token Errors
- Token expired: Returns 401 with message about expired token
- Invalid token: Returns 401 with authentication error
- Missing token: Returns 401 with message to sign in

## Best Practices for Unity Integration

1. **Token Storage**: Store JWT tokens securely using Unity's PlayerPrefs with encryption
2. **Error Recovery**: Implement retry logic for network failures
3. **Offline Mode**: Cache captured animals locally for offline viewing
4. **Image Optimization**: Compress images before upload to reduce bandwidth
5. **Batch Requests**: Use pagination for large lists (future API feature)
6. **Connection Pooling**: Reuse HTTP connections when possible
7. **Timeout Handling**: Set appropriate timeouts for API calls (recommended: 30 seconds)
8. **SSL/TLS**: Use HTTPS in production for secure communication

## Testing the API

### Using cURL

Login:
```bash
curl -X POST http://localhost:3000/api/login \
  -H "Content-Type: application/json" \
  -d '{"user":{"email":"test@example.com","password":"password123"}}'
```

Upload Capture:
```bash
curl -X POST http://localhost:3000/api/captures \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -F "photo=@/path/to/photo.jpg" \
  -F "title=My Capture" \
  -F "description=Found in the park"
```

Get Captured Animals:
```bash
curl -X GET http://localhost:3000/api/captured_animals \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Notes

- The API automatically processes uploaded photos using AI vision (OpenAI) to identify creatures
- Processing happens asynchronously via background jobs
- Real animals are identified by scientific name with accurate data
- Humans in photos are playfully identified as fantasy creatures (e.g., "Corporate Wizard", "Forest Elf", "Tech Wizard")
- Fantasy creatures receive made-up Latin names (e.g., "Homo magicus", "Trollius montanus")
- Shiny variants have a 1/4096 chance of appearing
- Stats are calculated based on level and base stats from the Animal model
- The debug interface is available at `/debug` in development mode only