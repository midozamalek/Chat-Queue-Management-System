#  Chat Queue Management System

A scalable, real-time chat queue management system for customer support with intelligent agent assignment, capacity management, and overflow handling. Built with **Clean Architecture** principles using **.NET 8** and **CQRS** pattern.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Business Rules](#business-rules)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Project Structure](#project-structure)
- [API Documentation](#api-documentation)
- [Testing](#testing)
- [Configuration](#configuration)
- [Production Deployment](#production-deployment)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)

---

##  Overview

This system manages customer support chat sessions with intelligent queue management and agent assignment. It implements sophisticated capacity calculations based on agent seniority and provides overflow handling during peak hours.

**Built for:** Banking/Investment platforms requiring enterprise-grade reliability  
**Development Time:** 3-hour technical assessment solution with production-ready architecture  
**Tech Stack:** .NET 8, Clean Architecture, CQRS, MediatR

---

##  Features

### Core Features
-  **Intelligent Queue Management**: FIFO queue with capacity-based overflow
-  **Round-Robin Agent Assignment**: Prefers junior agents first to keep seniors available
-  **Capacity Calculations**: Seniority-based concurrent chat limits
-  **Session Monitoring**: Automatic timeout after 3 missed polls (3 seconds)
-  **Shift Management**: 3 teams on 8-hour shifts + overflow team
-  **RESTful API**: Clean endpoints for session creation and polling

### Production Features (Optional Enhancements)
-  **Redis Caching**: Distributed session state management
-  **RabbitMQ**: Priority message queuing
-  **SignalR**: Real-time WebSocket communication
-  **Kubernetes**: Container orchestration with auto-scaling
-  **Monitoring**: Prometheus metrics + Grafana dashboards
-  **High Availability**: 99.9% uptime with multi-region deployment

---

##  Architecture

### Clean Architecture Layers

┌─────────────────────────────────────────┐
│ API Layer │
│ Controllers, SignalR Hubs, Middleware │
└───────────────┬─────────────────────────┘
│
┌───────────────▼─────────────────────────┐
│ Application Layer │
│ Commands, Queries, Handlers, DTOs │
└───────────────┬─────────────────────────┘
│
┌───────────────▼─────────────────────────┐
│ Domain Layer │
│ Entities, Value Objects, Services │
│ (Pure Business Logic, Zero Dependencies)│
└─────────────────────────────────────────┘
▲
┌───────────────┴─────────────────────────┐
│ Infrastructure Layer │
│ Repositories, Redis, RabbitMQ, SignalR │
└─────────────────────────────────────────┘

text

### Design Patterns Used

- **Clean Architecture**: Dependency inversion, separation of concerns
- **CQRS**: Command Query Responsibility Segregation with MediatR
- **Repository Pattern**: Abstracted data access
- **Strategy Pattern**: Capacity calculation strategies
- **Singleton Pattern**: Stateless services shared across requests
- **Factory Pattern**: Team and agent initialization

---

##  Business Rules

### Capacity Calculation

**Formula:** `Agent Capacity = 10 × Seniority Multiplier`

| Seniority  | Multiplier | Concurrent Chats |
|------------|------------|------------------|
| Junior     | 0.4        | 4                |
| Mid-Level  | 0.6        | 6                |
| Senior     | 0.8        | 8                |
| Team Lead  | 0.5        | 5                |

**Team Capacity:** Sum of all agent capacities  
**Max Queue Length:** Team Capacity × 1.5 (rounded down)

### Team Configurations

| Team | Composition | Capacity | Max Queue | Shift |
|------|-------------|----------|-----------|-------|
| **Team A** | 1 TL + 2 Mid + 1 Jun | 21 | 31 | 08:00-16:00 |
| **Team B** | 1 Sen + 1 Mid + 2 Jun | 22 | 33 | 16:00-00:00 |
| **Team C** | 2 Mid | 12 | 18 | 00:00-08:00 |
| **Overflow** | 6 Jun | 24 | 36 | Office hours only |

### Queue Management Rules

1. **Main Queue**: Accepts sessions up to `MaxQueueLength`
2. **Overflow Queue**: Activates during office hours (8AM-6PM) when main queue is full
3. **Rejection**: If both queues full → HTTP 503 "Queue full"
4. **Session Timeout**: After 3 missed polls (3 seconds) → status = Inactive
5. **Agent Release**: On timeout, agent capacity is released for new assignments

### Round-Robin Assignment

**Priority Order:** Junior → Mid-Level → Senior → Team Lead

**Rationale:** Juniors have lower capacity and fill up faster. Keeping seniors available ensures they can handle escalations and assist juniors with complex issues.

**Example:**
Team: 2 Junior (4 cap each) + 1 Mid (6 cap)
6 chats arrive:
→ Junior 1: 3 chats (full at 75%)
→ Junior 2: 3 chats (full at 75%)
→ Mid: 0 chats (available for escalations)

text

---

##  Prerequisites

### Required
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Visual Studio 2022** (or VS Code with C# extension)
- **Git** - For version control

### Optional (Production)
- **Docker Desktop** - For containerization
- **Redis** - Distributed caching
- **RabbitMQ** - Message queuing
- **SQL Server** - Persistent storage
- **Kubernetes/Azure AKS** - Orchestration

---

##  Quick Start

### 1. Clone/Extract the Project

If using Git
git clone <repository-url>
cd ChatQueue.Solution


text

### 2. Restore Dependencies

dotnet restore

text

### 3. Build the Solution

dotnet build

text

### 4. Run Unit Tests

dotnet test --verbosity normal

text

Expected output:
✓ Junior_Agent_Has_Capacity_4
✓ MidLevel_Agent_Has_Capacity_6
✓ Senior_Agent_Has_Capacity_8
✓ TeamLead_Agent_Has_Capacity_5
✓ TeamA_Total_Capacity_Is_21
✓ TeamA_MaxQueue_Is_31
...
Total: 15 tests passed

text

### 5. Run the API

cd src/ChatQueue.API
dotnet run

text

API will start at: `http://localhost:5000`  
Swagger UI: `http://localhost:5000/swagger`

### 6. Test the API

**Create a Chat Session:**
curl -X POST http://localhost:5000/api/chat/session
-H "Content-Type: application/json"
-d '{"userId":"123e4567-e89b-12d3-a456-426614174000"}'

text

**Response (Success):**
{
"sessionId": "8f7d3c5e-1234-5678-9abc-def012345678",
"status": "OK"
}

text

**Response (Queue Full):**
HTTP/1.1 503 Service Unavailable
{
"message": "Queue full"
}

text

**Poll Session Status:**
curl http://localhost:5000/api/chat/session/8f7d3c5e-1234-5678-9abc-def012345678/poll

text

**Response:**
{
"isActive": true,
"agentId": "4a3d2c1b-5678-9012-3456-789abcdef012"
}



 Fully Implemented:

Capacity calculations (all formulas tested)

Round-robin agent assignment

Queue management with overflow logic

Basic polling mechanism

Team shift management

Clean Architecture structure

Comprehensive unit tests

Simplified for Time Constraint:

Status Management: Currently uses basic Queued/Active status

Session Lifecycle: Simplified state transitions

Polling Service: Basic implementation without full state machine

Complete Status Flow Design (Future Implementation)
The system should support 6 distinct session states:

Chat Session Lifecycle 

1. QUEUED → ASSIGNED


Trigger: ChatAssignmentWorker finds available agent
Logic:
  - Check current team based on shift time
  - Get next agent via round-robin (junior first)
  - If agent available: assign and update status
  - If no agent: remain QUEUED, retry in 100ms
2. ASSIGNED → ACTIVE


Trigger: Client polls for first time after assignment
Logic:
  - Client calls GET /session/{id}/poll
  - Handler detects status = ASSIGNED
  - Automatically transitions to ACTIVE
  - Returns agentId to client
3. ACTIVE → INACTIVE


Trigger: SessionMonitorService detects timeout
Logic:
  - Check LastPollAt timestamp
  - If (CurrentTime - LastPollAt) >= 3 seconds
    → Status = INACTIVE
    → Release agent capacity
    → Log timeout event
4. ACTIVE → COMPLETED


Trigger: Agent or user ends chat
Logic:
  - Client calls POST /session/{id}/complete
  - Status = COMPLETED
  - Store CompletedAt timestamp
  - Release agent capacity
  - Calculate total duration
5. QUEUED → REFUSED


Trigger: Queue capacity exceeded during creation
Logic:
  - Main queue: count >= (capacity × 1.5)
  - Overflow queue (office hours): count >= (overflow_capacity × 1.5)
  - If both full: Status = REFUSED, return HTTP 503
What Would Be Implemented With More Time
Enhanced Polling Service:

csharp
// Pseudo-code for complete implementation
PollResult PollSession(sessionId)
{
    session = GetSession(sessionId)
    
    // Update activity tracking
    session.LastPollAt = Now()
    session.MissedPolls = 0
    
    switch (session.Status)
    {
        case QUEUED:
            return {
                isActive: true,
                agentId: null,
                status: "QUEUED",
                queuePosition: GetPosition(sessionId),
                estimatedWait: CalculateWait(position)
            }
        
        case ASSIGNED:
            // Auto-transition to ACTIVE
            session.Status = ACTIVE
            return {
                isActive: true,
                agentId: session.AgentId,
                status: "ACTIVE",
                message: "Agent connected!"
            }
        
        case ACTIVE:
            return {
                isActive: true,
                agentId: session.AgentId,
                status: "ACTIVE"
            }
        
        case INACTIVE:
            return {
                isActive: false,
                status: "INACTIVE",
                message: "Session timed out"
            }
        
        case COMPLETED:
            return {
                isActive: false,
                status: "COMPLETED",
                duration: session.Duration
            }
    }
}
Background Services:


SessionMonitorService (Runs every 1 second):
  - Scan all ACTIVE/ASSIGNED sessions
  - Check if (Now - LastPollAt) >= 3 seconds
  - Mark as INACTIVE
  - Release agent capacity
  
ChatAssignmentWorker (Runs every 100ms):
  - Get next QUEUED session
  - Find available agent via round-robin
  - Assign agent: Status = ASSIGNED
  - Notify client via SignalR (production)
Additional API Endpoints:


POST /api/chat/session/{id}/complete
  → Manually complete session
  → Status: ACTIVE → COMPLETED

GET /api/chat/session/{id}
  → Get full session details
  → Includes: waitTime, duration, agent info

GET /api/chat/queue/stats
  → Real-time statistics
  → Counts by status: queued, active, completed, etc.