# TO-DO-List

# Todo Realtime (ASP.NET Core + GraphQL + React)

## Run locally (without Docker)
1. Backend:
- Go to `backend/`
- `dotnet restore`
- `dotnet run`
- GraphQL will be available at `http://localhost:5000/graphql`

2. Frontend:
- Go to `frontend/`
- `npm install`
- In `.env` (or before run) install:
- `VITE_API_HTTP=http://localhost:5000/graphql`
- `VITE_API_WS=ws://localhost:5000/graphql`
- `npm run dev` (run Vite)

## Run in Docker
- `docker-compose up --build`
- Backend: http://localhost:5000/graphql
- Frontend: http://localhost:5173

## How to use
- UI allows adding a task (Title + Description) and switching the status.
- Subscriptions: when one session creates/updates a task, other clients will see the update immediately.

## Possible improvements
- Authorization (JWT).
- Migration to SQL Server / Postgres for production.
- Relay (as you asked) - you can replace Apollo with Relay Modern.
- More advanced UI, pagination, filters, e2e tests.

## GraphQL API Examples

Once the backend is running, you can test the API via GraphQL Playground.

### 1. Create a Task
```graphql
mutation {
  addTask(input: { title: "Write documentation", description: "Finish the README" }) {
    id
    title
    description
    isCompleted
  }
}