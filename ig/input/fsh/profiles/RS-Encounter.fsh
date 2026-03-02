Profile: RS_Encounter
Parent: Encounter
Id: rs-encounter
Title: "RS Encounter (demo profile)"
Description: "RS demo profil za Encounter uskladjen sa mapperom: obavezni encounter-id, status i subject; period/type/reasonCode su opcioni."

* identifier 1..*

// SLICING: seci identifier listu po system
* identifier ^slicing.discriminator.type = #value
* identifier ^slicing.discriminator.path = "system"
* identifier ^slicing.rules = #open

// Obavezno: izvorni ID encounter-a (encounters.csv ID)
* identifier contains sourceEncounterId 1..1
* identifier[sourceEncounterId].system 1..1
* identifier[sourceEncounterId].system = "urn:synthea:encounter-id" (exactly)
* identifier[sourceEncounterId].value 1..1

// Obavezno: status i pacijent
* status 1..1
* subject 1..1
* subject only Reference(Patient)

// Opcioni elementi (mapper ih setuje samo kad ima podatke)
* period 0..1
* type 0..*
* reasonCode 0..*