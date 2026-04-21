# SDD — Sprint 1 MVP: wireframe-api Backend Specifications

## 1. Overview

This document specifies the complete backend API for Sprint 1 MVP of the wireframe-editor module. The specifications cover all REST endpoints, DTO structures, HTTP status codes, validation rules, error responses, and the XML export schema required for the MVP.

**Associated User Stories**: HU-01, HU-02, HU-03, HU-04, HU-16

**Stack**: .NET 8, C# 12, MongoDB, SignalR

---

## 2. MongoDB Collection Schema

### Collection: `proyectos`

```json
{
  "_id": ObjectId,
  "id": "string (GUID)",
  "nombre": "string (required, max 200 chars)",
  "tipoDispositivo": "string (enum: escritorio|tablet|móvil)",
  "componentes": [
    {
      "id": "string (GUID)",
      "tipo": "string (enum: botón|campoTexto|contenedor|tarjeta|icono|texto)",
      "posicion": { "x": "int", "y": "int" },
      "dimension": { "width": "int", "height": "int" },
      "etiqueta": "string",
      "requisitoVinculado": "string|null",
      "contenedorId": "string|null",
      "layout": "string|null (vertical|horizontal|null)",
      "gap": "int (default: 0)",
      "padding": "int (default: 0)",
      "historial": [
        {
          "autor": "string",
          "timestamp": "DateTime",
          "tipoCambio": "string"
        }
      ]
    }
  ],
  "creadoEn": "DateTime",
  "modificadoEn": "DateTime"
}
```

**Indexes**:

- `{ "id": 1 }` — Unique, primary key for lookups
- `{ "nombre": 1 }` — For user project listing
- `{ "creadoEn": -1 }` — Sorting by creation date

---

## 3. API Endpoints Specification

### 3.1 Proyectos Endpoints

#### POST /api/proyectos

Create a new wireframe project.

**Request DTO**:

```json
{
  "nombre": "string (required, max 200 chars)",
  "tipoDispositivo": "string (required, enum: escritorio|tablet|móvil)"
}
```

**Response DTO (201 Created)**:

```json
{
  "id": "string (GUID)",
  "nombre": "string",
  "tipoDispositivo": "string",
  "componentes": [],
  "creadoEn": "DateTime (ISO 8601)",
  "modificadoEn": "DateTime (ISO 8601)"
}
```

**HTTP Status Codes**:

- `201 Created` — Project created successfully
- `400 Bad Request` — Missing or invalid fields
- `401 Unauthorized` — Invalid or missing JWT token
- `500 Internal Server Error` — MongoDB connection failure

**Validation Rules**:

| Field | Rule |
|-------|------|
| nombre | Required, non-empty, max 200 characters |
| tipoDispositivo | Required, must be one of: escritorio, tablet, móvil |

**Error Response (400)**:

```json
{
  "error": "ValidationError",
  "message": "Invalid request body",
  "details": [
    { "field": "nombre", "message": "Nombre is required" },
    { "field": "tipoDispositivo", "message": "Tipo de dispositivo must be escritorio, tablet, or móvil" }
  ]
}
```

---

#### GET /api/proyectos

List all projects for the authenticated user.

**Request**: No body required

**Response DTO (200 OK)**:

```json
[
  {
    "id": "string",
    "nombre": "string",
    "tipoDispositivo": "string",
    "creadoEn": "DateTime",
    "modificadoEn": "DateTime"
  }
]
```

**HTTP Status Codes**:

- `200 OK` — Projects returned successfully
- `401 Unauthorized` — Invalid or missing JWT token
- `500 Internal Server Error` — MongoDB failure

**Note**: Returns only project metadata (id, nombre, tipoDispositivo, dates) — not full componente arrays for performance.

---

#### GET /api/proyectos/{id}

Get a specific project by ID.

**Request**: No body required

**Path Parameters**:

- `id` — Project GUID (string, required)

**Response DTO (200 OK)**:

```json
{
  "id": "string",
  "nombre": "string",
  "tipoDispositivo": "string",
  "componentes": [
    {
      "id": "string",
      "tipo": "string",
      "posicion": { "x": 0, "y": 0 },
      "dimension": { "width": 100, "height": 50 },
      "etiqueta": "string",
      "requisitoVinculado": null,
      "contenedorId": null,
      "layout": null,
      "gap": 0,
      "padding": 0,
      "historial": []
    }
  ],
  "creadoEn": "DateTime",
  "modificadoEn": "DateTime"
}
```

**HTTP Status Codes**:

- `200 OK` — Project returned successfully
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Project not found or belongs to another user
- `500 Internal Server Error` — MongoDB failure

**Error Response (404)**:

```json
{
  "error": "NotFound",
  "message": "Project not found",
  "details": "The project with id '{id}' does not exist"
}
```

---

#### PUT /api/proyectos/{id}

Update a project (partial update supported for autoguardado).

**Request DTO** (partial Projeto allowed):

```json
{
  "nombre": "string (optional, max 200 chars)",
  "tipoDispositivo": "string (optional, enum: escritorio|tablet|móvil)"
}
```

**Path Parameters**:

- `id` — Project GUID (string, required)

**Response DTO (200 OK)**:

```json
{
  "id": "string",
  "nombre": "string",
  "tipoDispositivo": "string",
  "componentes": [],
  "creadoEn": "DateTime",
  "modificadoEn": "DateTime"
}
```

**HTTP Status Codes**:

- `200 OK` — Project updated successfully
- `400 Bad Request` — Invalid field values
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Project not found
- `500 Internal Server Error` — MongoDB failure

**Validation Rules**:

| Field | Rule |
|-------|------|
| nombre | Optional, if provided must be non-empty, max 200 characters |
| tipoDispositivo | Optional, if provided must be escritorio, tablet, or móvil |

**Note**: This endpoint supports autoguardado (automatic save). On every update, `modificadoEn` is updated to current DateTime. Only provided fields are modified — other fields remain unchanged.

---

#### DELETE /api/proyectos/{id}

Delete a project permanently.

**Request**: No body required

**Path Parameters**:

- `id` — Project GUID (string, required)

**Response**: `204 No Content`

**HTTP Status Codes**:

- `204 No Content` — Project deleted successfully
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Project not found
- `500 Internal Server Error` — MongoDB failure

**Warning**: This operation is permanent and cannot be undone. All componentes and their historial are deleted.

---

### 3.2 Componentes Endpoints

#### POST /api/proyectos/{id}/componentes

Add a new component to a project.

**Request DTO** (Componente without id):

```json
{
  "tipo": "string (required, enum: botón|campoTexto|contenedor|tarjeta|icono|texto)",
  "posicion": { "x": "int", "y": "int" },
  "dimension": { "width": "int", "height": "int" },
  "etiqueta": "string",
  "requisitoVinculado": "string|null",
  "contenedorId": "string|null",
  "layout": "string|null",
  "gap": "int (default: 0)",
  "padding": "int (default: 0)"
}
```

**Path Parameters**:

- `id` — Project GUID (string, required)

**Response DTO (201 Created)**:

```json
{
  "id": "string (GUID)",
  "tipo": "string",
  "posicion": { "x": 0, "y": 0 },
  "dimension": { "width": 100, "height": 50 },
  "etiqueta": "string",
  "requisitoVinculado": null,
  "contenedorId": null,
  "layout": null,
  "gap": 0,
  "padding": 0,
  "historial": [
    {
      "autor": "string (userId from JWT)",
      "timestamp": "DateTime",
      "tipoCambio": "CREACION"
    }
  ]
}
```

**HTTP Status Codes**:

- `201 Created` — Component created successfully
- `400 BadRequest` — Missing or invalid fields
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Project not found
- `500 Internal Server Error` — MongoDB failure

**Validation Rules**:

| Field | Rule |
|-------|------|
| tipo | Required, must be one of: botón, campoTexto, contenedor, tarjeta, icono, texto |
| posicion.x | Required, must be >= 0 |
| posicion.y | Required, must be >= 0 |
| dimension.width | Required, must be > 0 |
| dimension.height | Required, must be > 0 |
| etiqueta | Optional, max 500 characters |
| requisitoVinculado | Optional, string (stored without validation) |
| contenedorId | Optional, string (must be existing componente id in project) |
| layout | Optional, must be vertical or horizontal if provided |
| gap | Optional, default 0, must be >= 0 |
| padding | Optional, default 0, must be >= 0 |

**Note**: Upon creation, a RegistroCambio entry is automatically added to historial with tipoCambio = "CREACION", autor = userId from JWT, timestamp = DateTime.UtcNow.

---

#### PUT /api/componentes/{id}

Update a component (partial update supported).

**Request DTO** (partial Componente allowed):

```json
{
  "tipo": "string (optional)",
  "posicion": { "x": "int", "y": "int" },
  "dimension": { "width": "int", "height": "int" },
  "etiqueta": "string",
  "requisitoVinculado": "string|null",
  "contenedorId": "string|null",
  "layout": "string|null",
  "gap": "int",
  "padding": "int"
}
```

**Path Parameters**:

- `id` — Component GUID (string, required)

**Response DTO (200 OK)**:

```json
{
  "id": "string",
  "tipo": "string",
  "posicion": { "x": 0, "y": 0 },
  "dimension": { "width": 100, "height": 50 },
  "etiqueta": "string",
  "requisitoVinculado": null,
  "contenedorId": null,
  "layout": null,
  "gap": 0,
  "padding": 0,
  "historial": [
    {
      "autor": "string",
      "timestamp": "DateTime",
      "tipoCambio": "ACTUALIZACION"
    }
  ]
}
```

**HTTP Status Codes**:

- `200 OK` — Component updated successfully
- `400 Bad Request` — Invalid field values
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Component not found
- `500 Internal Server Error` — MongoDB failure

**Note**: On update, a new RegistroCambio entry is added to historial with tipoCambio = "ACTUALIZACION". The component's containing project modificadoEn is also updated.

---

#### DELETE /api/componentes/{id}

Delete a component from a project.

**Request**: No body required

**Path Parameters**:

- `id` — Component GUID (string, required)

**Response**: `204 No Content`

**HTTP Status Codes**:

- `204 No Content` — Component deleted successfully
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Component not found
- `500 Internal Server Error` — MongoDB failure

**Cascade**: If the deleted component is a contenedor, all nested componentes have their contenedorId set to null (not deleted).

---

### 3.3 XML Export Endpoint

#### GET /api/proyectos/{id}/xml

Export a project as XML string matching wireframe.xsd schema.

**Request**: No body required

**Path Parameters**:

- `id` — Project GUID (string, required)

**Response DTO (200 OK)**:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<wireframe xmlns="http://agile.uci.cu/wireframe">
  <metadata>
    <id>{id}</id>
    <nombre>{nombre}</nombre>
    <tipoDispositivo>{tipoDispositivo}</tipoDispositivo>
    <creadoEn>{creadoEn}</creadoEn>
    <modificadoEn>{modificadoEn}</modificadoEn>
  </metadata>
  <componentes>
    <componente id="{id}" tipo="{tipo}" x="{x}" y="{y}" width="{w}" height="{h}">
      <etiqueta>{etiqueta}</etiqueta>
      <requisitoVinculado>{requisitoVinculado}</requisitoVinculado>
    </componente>
  </componentes>
</wireframe>
```

**Content-Type**: `application/xml`

**HTTP Status Codes**:

- `200 OK` — XML generated successfully
- `401 Unauthorized` — Invalid or missing JWT token
- `404 Not Found` — Project not found
- `500 Internal Server Error` — Serialization failure

**Error Response (500)**:

```json
{
  "error": "SerializationError",
  "message": "Failed to generate XML",
  "details": "Internal serialization error"
}
```

---

## 4. Common Error Responses

### 401 Unauthorized

```json
{
  "error": "Unauthorized",
  "message": "Invalid or missing authentication token",
  "details": "Please provide a valid JWT token in the Authorization header"
}
```

### 500 Internal Server Error

```json
{
  "error": "InternalServerError",
  "message": "An unexpected error occurred",
  "details": "Please contact the system administrator"
}
```

---

## 5. XML Schema Definition (wireframe.xsd)

```xml
<?xml version="1.0" encoding="UTF-8"?>
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"
           targetNamespace="http://agile.uci.cu/wireframe"
           xmlns="http://agile.uci.cu/wireframe">

  <xs:element name="wireframe">
    <xs:complexType>
      <xs:sequence>
        <xs:element name="metadata" type="MetadataType" minOccurs="1" maxOccurs="1"/>
        <xs:element name="componentes" type="ComponentesType" minOccurs="1" maxOccurs="1"/>
      </xs:sequence>
    </xs:complexType>
  </xs:element>

  <xs:complexType name="MetadataType">
    <xs:sequence>
      <xs:element name="id" type="xs:string"/>
      <xs:element name="nombre" type="xs:string"/>
      <xs:element name="tipoDispositivo" type="TipoDispositivoType"/>
      <xs:element name="creadoEn" type="xs:dateTime"/>
      <xs:element name="modificadoEn" type="xs:dateTime"/>
    </xs:sequence>
  </xs:complexType>

  <xs:complexType name="ComponentesType">
    <xs:sequence>
      <xs:element name="componente" type="ComponenteType" minOccurs="0" maxOccurs="unbounded"/>
    </xs:sequence>
  </xs:complexType>

  <xs:complexType name="ComponenteType">
    <xs:sequence>
      <xs:element name="etiqueta" type="xs:string" minOccurs="0"/>
      <xs:element name="requisitoVinculado" type="xs:string" minOccurs="0"/>
    </xs:sequence>
    <xs:attribute name="id" type="xs:string" use="required"/>
    <xs:attribute name="tipo" type="TipoComponenteType" use="required"/>
    <xs:attribute name="x" type="xs:int" use="required"/>
    <xs:attribute name="y" type="xs:int" use="required"/>
    <xs:attribute name="width" type="xs:int" use="required"/>
    <xs:attribute name="height" type="xs:int" use="required"/>
  </xs:complexType>

  <xs:simpleType name="TipoDispositivoType">
    <xs:restriction base="xs:string">
      <xs:enumeration value="escritorio"/>
      <xs:enumeration value="tablet"/>
      <xs:enumeration value="móvil"/>
    </xs:restriction>
  </xs:simpleType>

  <xs:simpleType name="TipoComponenteType">
    <xs:restriction base="xs:string">
      <xs:enumeration value="botón"/>
      <xs:enumeration value="campoTexto"/>
      <xs:enumeration value="contenedor"/>
      <xs:enumeration value="tarjeta"/>
      <xs:enumeration value="icono"/>
      <xs:enumeration value="texto"/>
    </xs:restriction>
  </xs:simpleType>

</xs:schema>
```

---

## 6. SignalR Hub (Sprint 2)

The SignalR Hub implementation is deferred to Sprint 2. The hub will be defined at `/hubs/wireframe` with the following methods, but is not part of Sprint 1 MVP.

**Server Methods** (called by client):

- `JoinProject(string proyectoId)`
- `LeaveProject(string proyectoId)`
- `UpdateComponente(string proyectoId, ComponenteDto componente)`

**Client Events** (emitted by server):

- `ComponenteActualizado(ComponenteDto componente)`
- `UsuarioConectado(string userId, string nombre)`
- `UsuarioDesconectado(string userId)`
- `ConflictoDetectado(string componenteId, string usuarioGanador)`

---

## 7. Acceptance Criteria

### 7.1 Create Project (POST /api/proyectos)

- [ ] Creates a new project with provided nombre and tipoDispositivo
- [ ] Returns 201 with the created project object
- [ ] Returns 400 when nombre is missing or empty
- [ ] Returns 400 when tipoDispositivo is invalid
- [ ] Stores created proyectos in MongoDB collection "proyectos"

### 7.2 List Projects (GET /api/proyectos)

- [ ] Returns all projects for the authenticated user
- [ ] Returns 200 with array of project metadata
- [ ] Returns 401 when JWT is missing or invalid

### 7.3 Get Project (GET /api/proyectos/{id})

- [ ] Returns the full project with all componentes
- [ ] Returns 404 when project does not exist
- [ ] Returns 200 with complete project object including historial

### 7.4 Update Project (PUT /api/proyectos/{id})

- [ ] Updates only provided fields (partial update)
- [ ] Updates modificadoEn timestamp automatically
- [ ] Returns 404 when project does not exist

### 7.5 Delete Project (DELETE /api/proyectos/{id})

- [ ] Permanently deletes project and all componentes
- [ ] Returns 204 on success
- [ ] Returns 404 when project does not exist

### 7.6 Add Component (POST /api/proyectos/{id}/componentes)

- [ ] Creates component with provided properties
- [ ] Generates unique GUID for component id
- [ ] Adds CREACION entry to historial
- [ ] Returns 201 with created component

### 7.7 Update Component (PUT /api/componentes/{id})

- [ ] Updates only provided fields
- [ ] Adds ACTUALIZACION entry to historial
- [ ] Updates containing project's modificadoEn

### 7.8 Delete Component (DELETE /api/componentes/{id})

- [ ] Removes component from project
- [ ] Clears contenedorId from nested componentes
- [ ] Returns 204 on success

### 7.9 Export XML (GET /api/proyectos/{id}/xml)

- [ ] Generates valid XML matching wireframe.xsd
- [ ] Returns Content-Type: application/xml
- [ ] Returns 404 when project does not exist

---

## 8. File Structure

```
wireframe-api/
├── Controllers/
│   ├── ProyectosController.cs
│   ├── ComponentesController.cs
│   └── ExportacionController.cs
├── Services/
│   ├── ProyectoService.cs
│   ├── ComponenteService.cs
│   ├── SerializacionService.cs
│   └── EventoService.cs
├── Repositories/
│   ├── ProyectoRepository.cs
│   └── ComponenteRepository.cs
├── Models/
│   ├── Proyecto.cs
│   ├── Componente.cs
│   └── RegistroCambio.cs
├── DTOs/
│   ├── Requests/
│   │   ├── CrearProyectoRequest.cs
│   │   ├── ActualizarProyectoRequest.cs
│   │   ├── CrearComponenteRequest.cs
│   │   └── ActualizarComponenteRequest.cs
│   └── Responses/
│       ├── ProyectoResponse.cs
│       └── ComponenteResponse.cs
├── Schemas/
│   └── wireframe.xsd
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

---

*Document Version: 1.0*
*Last Updated: April 2026*
*Associated Sprint: Sprint 1 MVP*