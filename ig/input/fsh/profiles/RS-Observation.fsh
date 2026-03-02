Profile: RS_Observation
Parent: Observation
Id: rs-observation
Title: "RS Observation (demo profile)"
Description: "RS demo profil za Observation iz Synthea observations.csv: obavezni upsert identifier, status, subject i code (LOINC); effective i encounter su opcioni; value moze biti Quantity ili string."

// ✅ Mapper uvek postavlja status + subject + code + identifier
* status 1..1
* subject 1..1
* subject only Reference(Patient)

* code 1..1
* code.coding 1..*
* code.coding.system 1..1
* code.coding.system = "http://loinc.org" (exactly)
* code.coding.code 1..1
* code.text 0..1

* identifier 1..*

// SLICING: identifier po system
* identifier ^slicing.discriminator.type = #value
* identifier ^slicing.discriminator.path = "system"
* identifier ^slicing.rules = #open

// Obavezno: stabilni upsert kljuc (SHA-256)
* identifier contains observationKey 1..1
* identifier[observationKey].system 1..1
* identifier[observationKey].system = "urn:synthea:observation-key" (exactly)
* identifier[observationKey].value 1..1

// Mapper setuje effective samo ako datum parse-uje
* effective[x] 0..1

// Encounter je opcioni 
* encounter 0..1
* encounter only Reference(Encounter)

// Value moze biti broj sa UCUM ili string
* value[x] 0..1
* value[x] only Quantity or string

// Ako je Quantity, mapper postavlja system UCUM i code iz "units"
* valueQuantity.system 0..1
* valueQuantity.system = "http://unitsofmeasure.org" (exactly)
* valueQuantity.value 0..1
* valueQuantity.unit 0..1
* valueQuantity.code 0..1