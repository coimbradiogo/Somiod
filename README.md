# SOMIOD — Service Oriented Middleware for Interoperability and Open Data

SOMIOD is a service-oriented middleware that lets IoT devices and applications exchange data through a single, resource-based REST API, with real-time notifications delivered over **MQTT**.

It was developed as an academic project for the Computer Engineering degree (Licenciatura em Engenharia Informática) at the Polytechnic Institute of Leiria (now University of Leiria and Oeste), Portugal.

<p align="center">
  <img src="docs/images/television-off.png" alt="Television client — OFF" height="160">
  &nbsp;&nbsp;
  <img src="docs/images/television-on.png" alt="Television client — ON" height="160">
</p>

## Overview

The middleware organises data in a simple hierarchy:

```
Application
 └── Container
      ├── Record        (data published by a device)
      └── Notification  (subscription: on creation / deletion → endpoint)
```

When a **Record** is created or deleted inside a **Container**, the middleware publishes it to the MQTT broker (Mosquitto) on the topic `<application>/<container>`, so any subscribed client reacts in real time.

### Demo scenario

The solution includes a smart-home demo: a **Remote** control turns a **Television** ON and OFF via the middleware.

```
 ┌──────────┐   REST / MQTT   ┌──────────────────┐   MQTT (Mosquitto)   ┌────────────┐
 │  Remote  │ ──────────────► │ SOMIOD Middleware │ ───────────────────► │ Television │
 └──────────┘                 │  ASP.NET Web API  │                      └────────────┘
                              │    + SQL Server   │
 ┌──────────────┐    REST     │                   │
 │ TestApplication │ ───────► │                   │
 └──────────────┘             └──────────────────┘
```

## Solution structure

| Project | Description |
|---|---|
| `Middleware` | ASP.NET Web API (.NET Framework 4.8) exposing the SOMIOD REST API, with Swagger docs, SQL Server persistence and MQTT publishing. |
| `Remote` | WinForms client that lists applications/containers and sends `ON` / `OFF` records via REST or MQTT. |
| `television` | WinForms client that subscribes to MQTT (or polls via HTTP) and shows the TV state. |
| `TestAplication` | WinForms client to create, update, delete and list every resource type (built with RestSharp). |

## REST API

Base route: `api/somiod`

| Method | Route | Action |
|---|---|---|
| `GET` | `/api/somiod` | Discover resources (requires the `somiod-locate` header) |
| `POST` | `/api/somiod` | Create an application |
| `GET` / `PUT` / `DELETE` | `/api/somiod/{application}` | Read / update / delete an application |
| `POST` | `/api/somiod/{application}` | Create a container |
| `GET` | `/api/somiod/{application}/containers` | List containers (`somiod-locate`) |
| `GET` / `PUT` / `DELETE` | `/api/somiod/{application}/{container}` | Read / update / delete a container |
| `POST` | `/api/somiod/{application}/{container}` | Create a record or a notification |
| `GET` / `DELETE` | `/api/somiod/{application}/{container}/record/{record}` | Read / delete a record |
| `GET` / `DELETE` | `/api/somiod/{application}/{container}/{notification}` | Read / delete a notification |

The `somiod-locate` header (`application`, `container`, `record` or `notification`) is used to discover resources. Full interactive documentation is available via **Swagger** when the middleware is running.

## Tech stack

- C# · .NET Framework 4.8 · ASP.NET Web API 2
- SQL Server (LocalDB)
- MQTT · Eclipse Mosquitto · M2Mqtt
- Swagger (Swashbuckle)
- Windows Forms · RestSharp

## Getting started

1. **Requirements:** Visual Studio 2019/2022 with the ASP.NET and .NET desktop workloads, SQL Server LocalDB, and [Mosquitto](https://mosquitto.org/download/) running on `localhost:1883`.
2. Clone the repository and open `Somiod.sln`.
3. Create the database by running `Middleware/App_Data/database.sql` (use `dropTables.sql` to reset).
4. Restore NuGet packages and start the `Middleware` project. Swagger is available at `/swagger`.
5. Start `television`, `Remote` and/or `TestAplication` (configure the solution for *Multiple startup projects*).

## Documentation

A description of each class and handler (in Portuguese) is available in [`docs/architecture-pt.txt`](docs/architecture-pt.txt).

## Authors

Academic team project — Polytechnic Institute of Leiria, 2024/2025.

- **Diogo Coimbra** — [@coimbradiogo](https://github.com/coimbradiogo)
- and team colleagues
