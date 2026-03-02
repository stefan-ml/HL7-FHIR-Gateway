Profile: RS_Patient
Parent: Patient
Id: rs-patient
Title: "RS Patient (demo profile)"
Description: "RS demo profil: obavezan patient-id (iz izvora), opciono broj osiguranja (RFZO demo), obavezno ime i prezime."

* identifier 1..*

//SLICING: seci identifier listu po system
* identifier ^slicing.discriminator.type = #value
* identifier ^slicing.discriminator.path = "system"
* identifier ^slicing.rules = #open

// Obavezno: izvorni ID pacijenta (dataset patient GUID)
* identifier contains sourcePatientId 1..1
* identifier[sourcePatientId].system 1..1
* identifier[sourcePatientId].system = "urn:synthea:patient-id" (exactly)
* identifier[sourcePatientId].value 1..1

// Opciono: broj osiguranja (dataset ssn)
* identifier contains rfzoInsuranceId 0..1
* identifier[rfzoInsuranceId].system 1..1
* identifier[rfzoInsuranceId].system = "urn:rs:rfzo:insurance-id" (exactly)
* identifier[rfzoInsuranceId].value 1..1

// Obavezno: ime i prezime
* name 1..*
* name.family 1..1
* name.given 1..*

// Obavezno: pol i datum rodjenja
* gender 1..1
* birthDate 1..1