# Todo & User Management API

A robust ASP.NET Core Web API project designed to manage Users and Todo items. This project demonstrates the implementation of CRUD operations, input validation, and custom middleware, developed with the assistance of AI tools.

## 🚀 Features

*   **User Management (CRUD):**
    *   Create new users with validation (Name, Email, Password).
    *   Retrieve all users or a specific user by ID.
    *   Update user details.
    *   Delete users.
*   **Todo Items Management:**
    *   Manage todo tasks linked to users.
*   **Middleware:**
    *   Custom `RequestLoggingMiddleware` to log incoming HTTP requests for monitoring and debugging.
*   **Validation:**
    *   Data annotations ensure data integrity (e.g., required fields, valid email formats).
*   **Documentation:**
    *   Integrated **Swagger UI** for interactive API testing and documentation.

## 🛠️ Technologies Used

*   **.NET 8.0** (ASP.NET Core Web API)
*   **C#**
*   **Swagger / OpenAPI**
*   **GitHub Copilot** (AI Assistant)

## 🤖 AI Assistance (GitHub Copilot)

This project was developed with the assistance of **GitHub Copilot**. Copilot was utilized for:
1.  **Code Generation:** Accelerating the writing of boilerplate code for Controllers and Models.
2.  **Debugging:** Identifying and resolving logic errors in the `UsersController`.
3.  **Refactoring:** Enhancing code readability and adhering to best practices.
4.  **Middleware Implementation:** Assisting in the creation of the request logging middleware pipeline.

## 📦 How to Run

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/Helal05/Building-a-Simple-API-with-Copilot
    ```
2.  **Navigate to the project directory:**
    ```bash
    cd TodoApiProject
    ```
3.  **Run the application:**
    ```bash
    dotnet run
    ```
4.  **Explore the API:**
    Open your browser and navigate to: `http://localhost:5030/swagger` to test the endpoints.

## 🧪 API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/users` | Get all users |
| `GET` | `/api/users/{id}` | Get user by ID |
| `POST` | `/api/users` | Create a new user |
| `PUT` | `/api/users/{id}` | Update an existing user |
| `DELETE` | `/api/users/{id}` | Delete a user |


