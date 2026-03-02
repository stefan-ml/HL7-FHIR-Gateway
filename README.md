# Overview

This project represents the practical implementation of a FHIR Gateway designed for healthcare data interoperability.
The gateway simulates integration of a heterogeneous legacy healthcare system and maps its internal data model to standardized HL7 FHIR R4 resources. The mapped resources are then published to a local HAPI FHIR Server instance.


# Architecture

- Legacy Dataset (CSV) - https://www.kaggle.com/datasets/imtkaggleteam/synthetic-medical-dataset
- Mapping Layer (.NET)
- HAPI FHIR Server (R4)

# Technologies

- .NET 9
- HL7 FHIR R4
- HAPI FHIR (Docker)
- RESTful API communication
- JSON serialization

# Supported FHIR Resources

1. Patient
2. Encounter
3. Observation

# Running the Project
1. docker run -p 8080:8080 hapiproject/hapi:latest
    FHIR base URL: http://localhost:8080/fhir
2. Run the Gateway: dotnet run

# Academic Context

This project was developed as part of a master's thesis focused on the applicability of HL7 FHIR standard in Serbia.