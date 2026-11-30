# Raya Container RAG Bot - System Overview & Architecture

This document provides the high-level architecture, data modeling, business rules, and future implementation roadmap for the **Raya Container Tracking RAG Bot**.

---

## 1. Project Goal

Enable warehouse and yard employees to ask questions about shipping containers in plain language (e.g., *"Is container serial 134FJSJ4234 in stock?", "Where is container ABC?", "What is the status of container XYZ?"*).

The bot will query a **Qdrant Cloud** vector collection (`Container_collection`) and provide real-time, accurate answers regarding location, stock status, and container condition.

---

## 2. Source Data Schema (SQL Database View)

> [!NOTE]
> Data is read directly from a **SQL Database View** (not multiple raw tables).  
> The view already provides the container status as readable text (e.g. `'ConfirmedDamage'`), eliminating the need for joins or numeric status ID lookups in the application code.

The View exposes the following 7 columns:

| Column Name | Data Type | Key Type | Description |
|---|---|---|---|
| `ContainerSerial` | `string` / `varchar` | **Primary Key** | Unique serial number of the container (e.g. `134FJSJ4234`) |
| `Agent` | `string` / `varchar` | Attribute | Freight / logistics agent handling the container |
| `ShippingLine` | `string` / `varchar` | Attribute | Carrier company (e.g. Maersk, MSC, CMA CGM) |
| `ContainerStatus` | `string` / `varchar` | Attribute | **Status name as text** (e.g. `Good`, `ConfirmedDamage`, `WaitingConfirmation`) |
| `Location` | `string?` | Attribute | Yard block/bay/row. **Can be `NULL` or whitespace!** |
| `InStock` | `bool` / `bit` | Attribute | `true` if container is inside facility; `false` otherwise |
| `ConfirmationDate` | `DateTime?` | Attribute | Date and time when the current status was confirmed |

---

## 3. Reference: Known Container Status Values

The SQL View returns one of the following standard status values:

| Status Name | Description / Meaning |
|---|---|
| `Good` | Operational and ready for dispatch / storage |
| `Damage` | Damaged container identified |
| `WaitingEOR` | Waiting for Estimate of Repair approval |
| `ConfirmedDamage` | Damage officially confirmed |
| `ConfirmedGood` | Inspected and confirmed in good condition |
| `WaitingConfirmation` | Pending inspection or confirmation |
| `Repaired` | Repair work finished and approved |
| `UnderRepair` | Currently undergoing maintenance in workshop |
| `WaitingCustomerConfirmation` | Awaiting approval from the customer/client |
| `LeftedToWorkShop` | Moved to workshop for repair work |
| `SPReceived` | Spare Parts received for repair |

---

## 4. Qdrant Vector Storage Strategy (`Container_collection`)

### A. Point Representation
Each container record from the SQL View is embedded and stored as a point in Qdrant:
- **Collection Name**: `Container_collection`
- **Point ID**: Deterministic UUID generated from `ContainerSerial` (ensures updating an existing container overwrites cleanly).
- **Vector**: Embeddings generated from a descriptive summary text of the container record.

### B. Payload Structure (Metadata)
Storing fields directly in the Qdrant payload enables both **fast exact filtering by serial** and **semantic similarity search**:

```json
{
  "container_serial": "134FJSJ4234",
  "agent": "Global Logistics",
  "shipping_line": "Maersk Line",
  "status": "ConfirmedDamage",
  "location": null,
  "in_stock": true,
  "confirmation_date": "2026-11-20T14:30:00Z",
  "text_representation": "Container serial 134FJSJ4234 managed by agent Global Logistics for shipping line Maersk Line. Current status: ConfirmedDamage. In stock: Yes. Location: Not registered in system. Confirmed on 2026-11-20."
}
```

---

## 5. Business Logic & Bot Response Rules

When an employee asks:
> *"Is container serial 134FJSJ4234 exist?"*

The system checks `InStock` and `Location` under these specific business rules:

### Scenario 1: Found in Stock with Recorded Location
- **Condition**: `InStock == true` AND `Location` has a value (not null/whitespace).
- **Bot Response**:
  > *"Yes, container **134FJSJ4234** exists and is currently **In Stock** at location **'{Location}'**. Status is **{ContainerStatus}**."*

### Scenario 2: Found in Stock BUT Location is NULL or Empty Space
- **Condition**: `InStock == true` AND (`Location == null` OR whitespace/empty).
- **Business Rule**: The container is physically in the yard, but workers manage its placement manually without a location entered into the system.
- **Bot Response**:
  > *"Yes, container **134FJSJ4234** exists and is currently **In Stock**, but its specific yard location is not recorded in the system (managed manually by yard workers). Status: **{ContainerStatus}**."*

### Scenario 3: Container Exists in History but NOT in Stock
- **Condition**: `InStock == false`.
- **Bot Response**:
  > *"Container **134FJSJ4234** is registered in the system but is **NOT in stock** (dispatched or released). Last status was **{ContainerStatus}** on {ConfirmationDate}."*

### Scenario 4: Container Not Found
- **Condition**: No match found in the View or Qdrant.
- **Bot Response**:
  > *"Container with serial **134FJSJ4234** was not found in the records."*

---

## 6. End-to-End Architecture Flow

```
[ SQL Database View ]
  (Single flattened view: ContainerSerial, Agent, ShippingLine, ContainerStatus [text], Location, InStock, ConfirmationDate)
       │
       ▼
[ ETL / Ingestion Worker ]
  (Reads view, prepares summary text, generates embeddings)
       │
       ▼
[ Qdrant Cloud: Container_collection ]
       ▲
       │  (1. Exact filter by container_serial OR 2. Semantic query)
       │
[ Chatbot / RAG API ]
       ▲
       │  (User asks: "is container serial 134FJSJ4234 in stock?")
       │
[ Yard Employee / User ]
```

---

## 7. Next Steps (When Ready to Implement)

1. **Model**:
   - Create a single `ContainerViewItem` C# class matching the SQL View columns.
2. **Database View Reader**:
   - Query the SQL View directly (via Dapper or EF Core) — no joins needed.
3. **Qdrant Ingestion Service**:
   - Upsert container points with the text status and metadata into `Container_collection`.
4. **Chatbot Service**:
   - Handle user inquiries, apply the location null-check logic, and return worker-friendly answers.
