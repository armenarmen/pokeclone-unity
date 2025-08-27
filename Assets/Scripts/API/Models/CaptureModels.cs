using System;

namespace PokeClone.API.Models
{
    [Serializable]
    public class CapturesResponse
    {
        public Capture[] captures;
    }

    [Serializable]
    public class CaptureResponse
    {
        public Capture capture;
    }

    [Serializable]
    public class Capture
    {
        public int id;
        public string title;
        public string description;
        public float latitude;
        public float longitude;
        public string captured_at;
        public string created_at;
        public string photo_url;
        public PhotoMetadata photo_metadata;
        public CapturedAnimal captured_animal;
    }

    [Serializable]
    public class PhotoMetadata
    {
        public string filename;
        public string content_type;
        public int byte_size;
    }

    [Serializable]
    public class CreateCaptureResponse
    {
        public string message;
        public Capture capture;
    }

    [Serializable]
    public class UpdateCaptureRequest
    {
        public string title;
        public string description;
    }

    [Serializable]
    public class UpdateCaptureResponse
    {
        public string message;
        public Capture capture;
    }

    [Serializable]
    public class DeleteCaptureResponse
    {
        public string message;
    }

    public class CaptureFormData
    {
        public byte[] photoBytes;
        public string filename;
        public string title;
        public string description;
        public float? latitude;
        public float? longitude;
        public DateTime? capturedAt;
    }
}