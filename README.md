# TheSandooq .NET API with Firebase Authentication

A modern .NET 9 Web API for managing Arabic savings funds (Sandooq), converted from the original ASP.NET MVC application and now powered by Firebase Authentication.

## Quick Start

### Prerequisites
- .NET 9 SDK
- Firebase Project with Authentication enabled
- Firebase Service Account Key

### Firebase Setup

1. **Create a Firebase Project**: Go to [Firebase Console](https://console.firebase.google.com/) and create a new project.
2. **Enable Authentication**: In your Firebase project, navigate to the "Authentication" section and enable the desired sign-in methods (e.g., Email/Password, Google Sign-In).
3. **Generate Service Account Key**: 
   - Go to **Project Settings** (gear icon) > **Service accounts** tab.
   - Click **Generate new private key** and download the JSON file.
   - **Rename** the downloaded JSON file to `decoded_firebase_key.json` and place it in the root directory of this project (`TheSandooqAPI/`).

### Installation & Running

1. **Clone or download the project**
2. **Navigate to the project directory**
   ```bash
   cd TheSandooqAPI
   ```

3. **Place your Firebase service account key**
   - Ensure `decoded_firebase_key.json` is in the project root directory

4. **Restore packages**
   ```bash
   dotnet restore
   ```

5. **Build the project**
   ```bash
   dotnet build
   ```

6. **Run the API**
   ```bash
   dotnet run
   ```

7. **Access the API**
   - API Base URL: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`

### Quick Test

Verify a Firebase ID Token:
```bash
curl -X POST http://localhost:5000/api/auth/verify-token \
  -H "Content-Type: application/json" \
  -d '{
    "idToken": "YOUR_FIREBASE_ID_TOKEN_HERE"
  }'
```

## Features

- ✅ Firebase Authentication integration
- ✅ Sandooq (savings fund) management
- ✅ Member management
- ✅ Income and expense tracking
- ✅ Category management
- ✅ Arabic language support
- ✅ Business rule enforcement
- ✅ RESTful API design
- ✅ Cross-platform compatibility

## Authentication Flow

1. **Client Authentication**: Client apps authenticate users with Firebase SDKs
2. **ID Token Retrieval**: Client obtains Firebase ID Token after successful authentication
3. **API Requests**: Client sends API requests with Firebase ID Token in Authorization header
4. **Server Verification**: API verifies token using Firebase Admin SDK
5. **User Context**: API creates/retrieves local user profile and authorizes requests

## API Endpoints

### Authentication
- `POST /api/auth/verify-token` - Verify Firebase ID Token and get/create user profile
- `GET /api/auth/profile` - Get user profile (requires Firebase token)
- `PUT /api/auth/profile` - Update profile (requires Firebase token)

### Sandooqs
- `GET /api/sandooqs` - List user's sandooqs
- `POST /api/sandooqs` - Create new sandooq
- `GET /api/sandooqs/{id}` - Get sandooq details
- `PUT /api/sandooqs/{id}` - Update sandooq
- `DELETE /api/sandooqs/{id}` - Delete sandooq

### Members
- `GET /api/sandooqs/{id}/members` - List members
- `POST /api/sandooqs/{id}/members` - Add member
- `DELETE /api/sandooqs/{id}/members/{memberId}` - Remove member

### Transactions
- `GET /api/sandooqs/{id}/transactions` - List all transactions
- `GET /api/sandooqs/{id}/transactions/incomes` - List incomes
- `GET /api/sandooqs/{id}/transactions/expenses` - List expenses
- `POST /api/sandooqs/{id}/transactions/incomes` - Add income
- `POST /api/sandooqs/{id}/transactions/expenses` - Add expense

### Categories
- `GET /api/sandooqs/{id}/transactions/categories` - List categories
- `POST /api/sandooqs/{id}/transactions/categories` - Create category

## Technology Stack

- **.NET 9** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM with SQLite
- **Firebase Authentication** - Secure, scalable authentication
- **Firebase Admin SDK** - Server-side Firebase integration
- **Arabic Language Support** - Full RTL support

## Project Structure

```
TheSandooqAPI/
├── Controllers/          # API controllers
├── Models/              # Data models
├── DTOs/                # Data transfer objects
├── Services/            # Business logic services
├── Data/                # Database context
├── Middleware/          # Custom middleware (Firebase auth)
├── Extensions/          # Extension methods
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration
├── decoded_firebase_key.json  # Firebase service account key
└── README.md           # This file
```

## Configuration

Update `appsettings.json` for your environment:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=sandooq.db"
  },
  "Firebase": {
    "ServiceAccountKeyPath": "decoded_firebase_key.json"
  }
}
```

## Database

The API uses SQLite by default. The database is automatically created on first run. For production, consider using SQL Server or PostgreSQL.

## Authentication

All protected endpoints require a Firebase ID Token in the Authorization header:

```
Authorization: Bearer your-firebase-id-token-here
```

To obtain a Firebase ID Token, use Firebase client SDKs:

**Web (JavaScript):**
```javascript
firebase.auth().currentUser.getIdToken().then(token => {
  // Use token in API requests
});
```

**Android:**
```java
FirebaseUser user = FirebaseAuth.getInstance().getCurrentUser();
user.getIdToken(true).addOnCompleteListener(task -> {
    String token = task.getResult().getToken();
    // Use token in API requests
});
```

**iOS:**
```swift
Auth.auth().currentUser?.getIDToken { token, error in
    // Use token in API requests
}
```

## CORS

The API is configured to allow all origins for development. Update CORS policy for production use.

## Client Integration

### Web Applications
Use the [Firebase Web SDK](https://firebase.google.com/docs/web/setup) to integrate Firebase Authentication.

### Mobile Applications
- **Android**: Use [Firebase Android SDK](https://firebase.google.com/docs/android/setup)
- **iOS**: Use [Firebase iOS SDK](https://firebase.google.com/docs/ios/setup)

### Example Client Code (JavaScript)

```javascript
// Initialize Firebase
import { initializeApp } from 'firebase/app';
import { getAuth, signInWithEmailAndPassword } from 'firebase/auth';

const firebaseConfig = {
  // Your Firebase config
};

const app = initializeApp(firebaseConfig);
const auth = getAuth(app);

// Sign in user
signInWithEmailAndPassword(auth, email, password)
  .then(async (userCredential) => {
    const user = userCredential.user;
    const idToken = await user.getIdToken();
    
    // Use idToken to call your API
    const response = await fetch('http://localhost:5000/api/auth/verify-token', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ idToken })
    });
    
    const result = await response.json();
    console.log('User profile:', result.data);
  });
```

## Original Application

This API is converted from the original TheSandooq MVC application available at:
https://github.com/AhmadAGH/TheSandooq.git

## License

This project maintains the same license as the original TheSandooq application.

