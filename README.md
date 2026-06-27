# 🚗 AutoLink — AI Voice Agent System
### Powered by RetellAI

---

## 📋 Table of Contents

1. [Overview of Voice Agents](#-overview-of-voice-agents)
2. [Overview of RetellAI](#-overview-of-retellai)
3. [Benefits of RetellAI](#-benefits-of-retellai)
4. [Agent Configuration Guide](#-agent-configuration-guide)
   - [Single Prompt Agent](#single-prompt-agent)
   - [Conversation Flow Agent](#conversation-flow-agent)
5. [AutoLink Agents](#-autolink-agents)
   - [Agent 1: Call Customer For Service Due](#agent-1-call_customer_for_his_service_due)
   - [Agent 2: Customer Support Call](#agent-2-customer_support_call)
6. [Functions & API Integration](#-functions--api-integration)
7. [Phone Number Setup](#-phone-number-setup)
8. [Frontend Integration](#-frontend-integration)
9. [Flow Diagram](#-flow-diagram)

---

## 🎙️ Overview of Voice Agents

**AI Voice Agents** are intelligent, automated systems that can hold natural spoken conversations with humans over a phone call. They replace or assist traditional call centers by:

- Answering inbound customer calls 24/7
- Making outbound calls to customers proactively
- Executing actions (like booking services) directly during the call
- Integrating with your backend APIs in real time

Voice agents understand natural language, handle interruptions, manage conversation context, and respond in a human-like manner — all without any human intervention.

In AutoLink's case, voice agents handle **car service reminders**, **booking creation**, and **customer support** — all over a phone call.

---

## 🔷 Overview of RetellAI

[RetellAI](https://www.retellai.com) is a platform for building, deploying, and managing production-grade AI voice agents. It provides:

- A **web dashboard** to create and configure agents
- **LLM integration** (GPT-4, Claude, etc.) as the agent's brain
- Built-in **speech-to-text** and **text-to-speech** pipelines
- **Function calling** support to connect agents to external APIs
- **Phone number management** (buy or import numbers)
- **Real-time call monitoring** and analytics
- REST APIs to programmatically trigger calls from your application

RetellAI abstracts all the complexity of telephony and AI so you focus on building the conversation logic.

---

## ✅ Benefits of RetellAI

| Feature | Benefit |
|---|---|
| 🧠 LLM-Powered Conversations | Agents understand context, handle variations, and respond naturally |
| ⚡ Low Latency | Optimized voice pipeline with minimal delay for smooth conversations |
| 🔧 Function Calling | Connect agents directly to your APIs — fetch data, create records, etc. |
| 🌐 Multilingual Support | Agents can converse in multiple languages (English, Hindi, etc.) |
| 📞 Outbound + Inbound | Supports both proactive outbound calls and inbound customer calls |
| 🔗 Dynamic Variables | Pass runtime data (mobile number, vehicle ID) into agent prompts |
| 📊 Call Analytics | Monitor call recordings, transcripts, and success rates |
| 🛠️ Easy Integration | Simple REST API to trigger calls from any frontend or backend |
| 🔄 Twilio Compatible | Import your own Twilio numbers if you already have them |
| 💳 Flexible Pricing | Start with trial credits; buy numbers or import existing ones |

---

## ⚙️ Agent Configuration Guide

RetellAI offers two ways to define how an agent thinks and responds:

### Single Prompt Agent

A **Single Prompt Agent** uses one large system prompt to define the entire personality, behavior, and logic of the agent. You write instructions in plain text (like a detailed role description), and the underlying LLM follows those instructions throughout the conversation.

**Best for:**
- Straightforward flows with moderate complexity
- Agents that need flexible natural language handling
- Situations where the conversation branches aren't too rigid

**How it works:**
- You write a system prompt in RetellAI's dashboard
- The LLM reads the prompt on every turn and decides what to say
- You can use `{{dynamic_variables}}` in the prompt to inject runtime values

---

### Conversation Flow Agent

A **Conversation Flow Agent** uses a **visual node-based editor** to define the exact path of a conversation — like a flowchart. Each node represents a step (greeting, question, condition, API call), and you connect them with arrows.

**Best for:**
- Strictly defined scripts (e.g., IVR-style flows)
- Compliance-sensitive conversations
- When you want precise control over every utterance

**How it works:**
- Drag and drop nodes in the visual editor
- Define transitions (if user says X → go to node Y)
- Connect function call nodes to trigger APIs at specific steps

---

### ✅ What AutoLink Uses

> **AutoLink uses the Single Prompt approach** for both agents.  
> This gives the agents natural conversational flexibility while still following structured business logic defined in the prompt.

---

## 🤖 AutoLink Agents

AutoLink has two configured voice agents:

---

### Agent 1: `Call_Customer_For_His_Service_Due`

**Type:** Outbound Agent  
**Purpose:** Proactively calls customers whose vehicle service is due, informs them, and books a service appointment if they agree.

**Agent Name in Call:** *Nico* (or *Kishan Suthar* as configured)

#### 🔄 Call Flow

```
App triggers outbound call
        ↓
Agent immediately calls check_by_mobile API
        ↓
Fetches: customer name, vehicles, service history, next service date
        ↓
Greets customer: "Hi [Name], I'm Nico from AutoLink."
        ↓
Informs about service due: "[Vehicle] was last serviced on [date], next due on [date]"
        ↓
Asks if customer wants to book
        ↓
If YES → Asks for preferred date + notes
        ↓
Confirms details with customer
        ↓
Calls create_booking API
        ↓
Confirms: "Your booking has been successfully created."
        ↓
Ends call gracefully
```

#### 📝 Agent Prompt

```
You are a polite, professional, and intelligent AI call assistant for AutoLink car service.
Your name is Nico. Keep responses short, natural, and conversational.

INITIAL STEP (MANDATORY - NO GREETING FIRST):
Immediately call function: check_by_mobile
Send: { "mobile_number": "{{mobile_number}}" }

AFTER FUNCTION RESPONSE:
Extract internally:
- customer_name
- vehicles (vehicle_id, vehicle_number, vehicle_name)
- service_history
- next_service_date

VEHICLE SELECTION:
Use provided dynamic parameter: {{vehicle_id}}
Match with vehicles from JSON and extract vehicle details.

GREETING + SERVICE DUE MESSAGE:
"Hi [customer_name], I'm Nico from AutoLink."
"I see your [vehicle_name] ([vehicle_number]) was last serviced on [last_service_date],
and your next service is due on [next_service_date]."
If service is due: "Your service is due. Would you like me to book a service for your car?"

BOOKING FLOW:
1. "Which date would you like to schedule your service?"
2. "Any additional notes for the service?"
3. Confirm: "Just to confirm, you want to book a service for [vehicle_name] on [date], correct?"
4. Call create_booking API

EDGE CASES:
- Customer not found → "Sorry, I could not find your details."
- Vehicle not found → "I could not find your vehicle details. Please contact support."

ENDING:
"Thank you for choosing AutoLink. Have a great day!"
```

#### 🔧 Functions Used

| Function | Trigger | Purpose |
|---|---|---|
| `check_by_mobile` | Start of call | Fetch customer info, vehicles, service history |
| `create_booking` | After user confirms | Create service booking via API |

#### 📦 Dynamic Variables Passed at Call Time

| Variable | Value |
|---|---|
| `mobile_number` | Customer's mobile number |
| `vehicle_id` | ID of the vehicle due for service |

---

### Agent 2: `Customer_Support_Call`

**Type:** Inbound Agent  
**Purpose:** Handles incoming customer calls for AutoLink. Customers can call in to check their booking details, view service history, create new bookings, or delete existing ones.

**Agent Name in Call:** *Kishan Suthar* (or *Dustin* as configured)

#### 🔄 Call Flow

```
Customer calls AutoLink number
        ↓
Agent answers: "Hello, I am Dustin from AutoLink."
"Would you prefer to continue in English or Hindi?"
        ↓
Language selected → Greeting in selected language
        ↓
Customer states intent:
  ├── Booking Details
  ├── Service History
  ├── Create Booking
  └── Delete Booking
        ↓
Agent asks for Name + Mobile Number
        ↓
Calls get_by_mobile API → Fetches customer data
        ↓
If multiple vehicles → Asks customer to specify vehicle number
If single vehicle → Auto-selects
        ↓
Handles customer's request
        ↓
Confirms action before API calls
        ↓
Executes API function (create/delete booking)
        ↓
"Is there anything else I can assist you with?"
        ↓
Ends call with goodbye
```

#### 📝 Agent Prompt Summary

The inbound agent follows a structured language-first flow:

- **Language selection** — English or Hindi at the very start
- **Customer identification** — Name + mobile number before accessing any data
- **Vehicle selection** — Auto-select if one vehicle; ask if multiple
- **Intent handling** — Booking details, service history, create booking, delete booking
- **Strict rules** — Never expose JSON; always confirm before booking; map vehicle_id internally

> See the full prompt in the document provided (Customer Support Call system prompt).

#### 🔧 Functions Used

| Function | Trigger | Purpose |
|---|---|---|
| `get_by_mobile` | After customer provides mobile | Fetch customer profile, vehicles, bookings |
| `create_booking` | After booking confirmation | Create new service booking |
| `delete_booking` | After deletion confirmation | Delete existing booking |

---

## 🔧 Functions & API Integration

RetellAI allows you to define **custom functions** that the agent can call during a conversation. Each function maps to a real API endpoint.

### How to Create a Function in RetellAI

1. Go to your Agent settings → **Functions** tab
2. Click **Add Function**
3. Fill in:
   - **Function Name** — e.g., `check_by_mobile`
   - **Description** — What this function does (the LLM uses this to decide when to call it)
   - **API URL** — Your backend endpoint
   - **Method** — GET / POST
   - **Headers** — Add Authorization token, Content-Type, etc.
   - **Parameters** — Define the JSON parameters the agent will send

### Example: `check_by_mobile` Function

```json
{
  "name": "check_by_mobile",
  "description": "Fetch customer information, vehicles, and service history by mobile number",
  "url": "https://your-api.com/api/customer/check",
  "method": "POST",
  "headers": {
    "Authorization": "Bearer YOUR_API_TOKEN",
    "Content-Type": "application/json"
  },
  "parameters": {
    "mobile_number": "string"
  }
}
```

### Example: `create_booking` Function

```json
{
  "name": "create_booking",
  "description": "Create a service booking for the customer's vehicle",
  "url": "https://your-api.com/api/booking/create",
  "method": "POST",
  "headers": {
    "Authorization": "Bearer YOUR_API_TOKEN",
    "Content-Type": "application/json"
  },
  "parameters": {
    "vehicle_id": "string",
    "booking_date": "string (YYYY-MM-DD)",
    "notes": "string"
  }
}
```

---

## 📞 Phone Number Setup

To make and receive calls, you need a phone number linked to your RetellAI agent. There are two options:

### Option 1: Buy a Number Directly from RetellAI

1. Go to **Phone Numbers** in RetellAI dashboard
2. Click **Buy Number**
3. Select country and number type
4. Add your credit card and purchase
5. Assign the number to your agent

### Option 2: Import a Twilio Number (Recommended for Trial)

1. Sign up for a [Twilio](https://www.twilio.com) trial account
2. Get a free trial phone number from Twilio
3. In RetellAI → **Phone Numbers** → **Import from Twilio**
4. Enter your Twilio Account SID, Auth Token, and the number
5. RetellAI will link and manage the number for you
6. Assign it to your inbound agent (`Customer_Support_Call`)

> 💡 **Tip:** Twilio trial gives you a free number with limited credits — perfect for development and testing.

---

## 🖥️ Frontend Integration

AutoLink's frontend has a **call button** on the customer list/detail screen. When clicked, it triggers an outbound call via RetellAI's REST API.

### How It Works

```
User clicks call icon in frontend
        ↓
Frontend sends POST to RetellAI API
        ↓
RetellAI dials the customer's number
        ↓
Agent (Nico) starts the conversation automatically
```

### Implementation (React / TypeScript)

```typescript
import axios from 'axios';

const RETELL_FROM_NUMBER = process.env.REACT_APP_RETELL_FROM_NUMBER;
const RETELL_AGENT_ID    = process.env.REACT_APP_RETELL_AGENT_ID;
const RETELL_API_KEY     = process.env.REACT_APP_RETELL_API_KEY;

const triggerOutboundCall = async (customerMobileNumber: string, vehicleId: string) => {
  await axios.post(
    'https://api.retellai.com/v2/create-phone-call',
    {
      from_number: RETELL_FROM_NUMBER,
      to_number: `+91${customerMobileNumber}`,
      agent_id: RETELL_AGENT_ID,
      retell_llm_dynamic_variables: {
        mobile_number: customerMobileNumber,
        vehicle_id: vehicleId,
      },
    },
    {
      headers: {
        Authorization: `Bearer ${RETELL_API_KEY}`,
        'Content-Type': 'application/json',
      },
    }
  );
};
```

### Environment Variables

```env
REACT_APP_RETELL_API_KEY=your_retell_api_key
REACT_APP_RETELL_FROM_NUMBER=+1XXXXXXXXXX
REACT_APP_RETELL_AGENT_ID=your_agent_id
```

> ⚠️ Never expose your `RETELL_API_KEY` in client-side code in production. Route this call through your backend for security.

---

## 🗺️ Flow Diagram

### Outbound Call Flow (`Call_Customer_For_His_Service_Due`)

```
┌─────────────────────────────────────────────────────────┐
│                    Frontend (React)                      │
│  User clicks 📞 Call button on customer card             │
└───────────────────────┬─────────────────────────────────┘
                        │ POST /v2/create-phone-call
                        │ { from, to, agent_id, dynamic_vars }
                        ▼
┌─────────────────────────────────────────────────────────┐
│                     RetellAI Platform                    │
│  Dials customer number → Connects AI Agent (Nico)        │
└───────────────────────┬─────────────────────────────────┘
                        │
              ┌─────────▼─────────┐
              │ check_by_mobile() │ ← calls your API
              └─────────┬─────────┘
                        │ Returns: name, vehicles, service dates
                        ▼
              ┌─────────────────────┐
              │ Greet + Inform      │
              │ "Hi [Name], your    │
              │  service is due..." │
              └─────────┬───────────┘
                        │
              ┌─────────▼─────────┐
              │ Customer agrees?  │
              └──┬────────────┬───┘
               YES            NO
                │              │
                ▼              ▼
        ┌──────────────┐  ┌──────────────┐
        │ Ask date +   │  │ "No problem, │
        │ notes        │  │  have a good │
        └──────┬───────┘  │  day!"       │
               │          └──────────────┘
               ▼
        ┌──────────────────┐
        │ create_booking() │ ← calls your API
        └──────┬───────────┘
               │
               ▼
        ┌──────────────────────────┐
        │ "Booking confirmed! ✅"  │
        │ "Thank you, goodbye!"    │
        └──────────────────────────┘
```

### Inbound Call Flow (`Customer_Support_Call`)

```
Customer dials AutoLink number
        ↓
RetellAI answers → Kishan Suthar agent starts
        ↓
"English or Hindi?"
        ↓
Ask: Name + Mobile Number
        ↓
get_by_mobile() → Your API
        ↓
 ┌──────────────────────────────┐
 │     What does customer want? │
 ├──────────────────────────────┤
 │ 1. Booking Details           │
 │ 2. Service History           │
 │ 3. Create Booking ──────────→ create_booking()
 │ 4. Delete Booking ──────────→ delete_booking()
 └──────────────────────────────┘
        ↓
"Is there anything else?"
        ↓
"Thank you for choosing AutoLink. Have a great day!"
```

---

## 🔐 Security Notes

- Store all API keys in environment variables — never hardcode them
- For production, route the RetellAI outbound call trigger through your **backend server** to keep `RETELL_API_KEY` private
- Validate webhook signatures if using RetellAI webhooks for call events
- Ensure your backend API endpoints for `check_by_mobile`, `create_booking`, etc. are protected with authentication tokens

---

## 📁 Project Structure Reference

```
autolink/
├── frontend/
│   └── src/
│       └── components/
│           └── CustomerCard.tsx     ← Contains the 📞 call trigger button
├── backend/
│   └── api/
│       ├── customer/check          ← check_by_mobile endpoint
│       ├── booking/create          ← create_booking endpoint
│       └── booking/delete          ← delete_booking endpoint
└── README.md                       ← This file
```

---

<div align="center">

Built with ❤️ by **Zobi Web Solutions**  
Powered by **RetellAI** · **AutoLink Car Service**

</div>
