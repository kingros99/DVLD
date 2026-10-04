---
sessionId: session-261004-184036-1oye
---

# Requirements

### Overview & Goals
The DVLD application currently contains several places in the UI layer where a full entity object is fetched from the database, or an entity navigation property is accessed (triggering lazy loading / secondary database queries), solely to read an ID or a single scalar field (e.g., `PersonID`, `ApplicationID`, `Fees`, `DefaultValidityLength`). 

The goal of this task is to eliminate these redundant round-trips to the database by:
1. Identifying all locations where full objects are loaded just to access a single ID or field.
2. Creating dedicated, lightweight direct lookup methods in the Data Access Layer (DAL) that query only the required field using `ExecuteScalar`.
3. Creating corresponding Business Logic (BL) wrapper methods.
4. Refactoring UI forms and controls to call these direct methods instead of fetching entire entities or triggering lazy navigation properties.

### Scope
- **In Scope:**
  - DAL additions: `DriversData.GetPersonIDByDriverID`, `InternationalLicensesData.GetApplicationIDByInternationalLicenseID`, `LocalDrivingLicenseApplicationsData.GetApplicantPersonIDByLocalDrivingLicenseAppID`, `LicenseClassesData.GetDefaultValidityLengthByID`, and `TestsTypeData.GetTestTypeFeesByID`.
  - BL additions: `clsDriver.GetPersonIDByDriverID`, `clsInternationalLicense.GetApplicationIDByInternationalLicenseID`, `clsLocalDrivingLicenseApplications.GetApplicantPersonIDByLocalDrivingLicenseAppID`, `clsLicenseClass.GetDefaultValidityLengthByID`, and `clsTestType.GetTestTypeFees`.
  - UI refactoring across `frmManageInternationalLicesnseApplications`, `frmNewInternationalLicenseApplication`, `ctrlDriverInternationalLicenseInfo`, `frmManageLocalDrivingLicenseApplications`, `ctrlDrivingLicenseApplicationInfo`, `ctrlAddUpdateApppointment`, and `frmIssueDriverLicenseFirstTime`.
- **Out of Scope:**
  - Changing UI layout or visual components.
  - Rewriting existing entity retrieval methods when the full entity is genuinely required for UI display.

### User Stories
- **As a system user**, I want forms and dialogs to load and respond quickly without issuing multiple unnecessary database queries when opening dialogs or clicking actions.
- **As a developer**, I want clean, reusable direct lookup methods in DAL and BL layers so that single-field queries remain efficient, decoupled, and maintainable.

### Functional Requirements
- Directly retrieve `PersonID` from `DriverID` without instantiating `clsDriver` or loading `clsPerson`.
- Directly retrieve `ApplicationID` from `InternationalLicenseID` without instantiating `clsInternationalLicense`.
- Directly retrieve `ApplicantPersonID` from `LocalDrivingLicenseApplicationID` without instantiating `clsLocalDrivingLicenseApplications`.
- Directly retrieve `Fees` or `DefaultValidityLength` from `LicenseClassID` / `TestTypeID` without instantiating full metadata objects.
- Ensure all existing application workflows (viewing person history, issuing international licenses, viewing appointment info, issuing local licenses) maintain identical behavior and error handling.

# Technical Design

### Current Implementation
- `frmManageInternationalLicesnseApplications.cs`:
  - `clsDriver.GetDriverByID(...).PersonID` loads the entire `Driver` object (and potentially references) just to pass `PersonID` to `frmShowPersonLicenseHistory` and `FrmPersonInfo`.
- `frmNewInternationalLicenseApplication.cs`:
  - `LocalLicense.Driver.PersonID` triggers `clsLicense.Driver` lazy-loading `clsDriver.GetDriverByID(...)` just to read `PersonID`.
  - `clsInternationalLicense.GetInternationalLicenseByID(result.InternationalLicenseID).ApplicationID` fetches the full international license to read `ApplicationID`.
  - `clsApplicationType.GetApplicationTypeByID((int)enApplicationType.NewInternationalLicense).Fees` instantiates `clsApplicationType` when `clsApplicationType.GetApplicationTypeFeesByApplicationType(...)` can be used directly.
- `ctrlDriverInternationalLicenseInfo.cs`:
  - `_InternationalLicense.Driver.PersonID` triggers lazy loading of the driver object for `frmInternationalLicensePaidFees`.
- `frmManageLocalDrivingLicenseApplications.cs`:
  - `clsLocalDrivingLicenseApplications.GetLocaldrivingLicenseApplicationByID(id).ApplicantPersonID` fetches the entire local driving license application record and base application record.
- `ctrlDrivingLicenseApplicationInfo.cs`:
  - `localDrivingLicenseApplication.LicenseClass.Name` lazy loads `clsLicenseClass` when `clsGlobal.GetEnumDescription(localDrivingLicenseApplication.LicenseClassID)` is already available in memory.

### Key Decisions
- **Use `ExecuteScalar` in DAL for direct lookups**: Query only the exact required column (`SELECT PersonID FROM Drivers WHERE DriverID = @DriverID`, etc.) and return primitive types (`int`, `decimal`, `byte`) with fallback default values (`-1`, `0`).
- **Follow existing static DAL & BL naming conventions**: Expose static methods on the respective DAL data classes (e.g., `DriversData`, `LocalDrivingLicenseApplicationsData`) and provide clean static wrappers in the respective BL classes (e.g., `clsDriver`, `clsLocalDrivingLicenseApplications`).
- **Prefer Enum descriptions when applicable**: For fixed license class types where enum descriptions are established in `enLicenseClass`, use `clsGlobal.GetEnumDescription` instead of issuing queries to the database.

### Architecture Diagram
```mermaid
graph LR
    UI[UI Layer] -->|Call direct lookup| BL[Business Logic Layer]
    BL -->|Call ExecuteScalar query| DAL[Data Access Layer]
    DAL -->|SELECT Single Column| DB[(SQL Server Database)]
```

### Proposed Changes by Layer & File

#### 1. DAL Layer (`DAL/`)
- `DriversData.cs`:
  - `public static int GetPersonIDByDriverID(int driverID)`
- `InternationalLicensesData.cs`:
  - `public static int GetApplicationIDByInternationalLicenseID(int internationalLicenseID)`
- `LocalDrivingLicenseApplicationsData.cs`:
  - `public static int GetApplicantPersonIDByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)`
- `LicenseClassesData.cs`:
  - `public static byte GetDefaultValidityLengthByID(int licenseClassID)`
- `TestsTypeData.cs`:
  - `public static decimal GetTestTypeFeesByID(int testTypeID)`

#### 2. BL Layer (`BL/BL/`)
- `clsDriver.cs`:
  - `public static int GetPersonIDByDriverID(int driverID)`
- `clsInternationalLicense.cs`:
  - `public static int GetApplicationIDByInternationalLicenseID(int internationalLicenseID)`
- `clsLocalDrivingLicenseApplications.cs`:
  - `public static int GetApplicantPersonIDByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)`
- `clsLicenseClass.cs`:
  - `public static byte GetDefaultValidityLengthByID(int licenseClassID)`
- `clsTestType.cs`:
  - `public static decimal GetTestTypeFees(enTestType testTypeID)`

#### 3. UI Layer (`UI/`)
- `Applications/International License/frmManageInternationalLicesnseApplications.cs`
- `Applications/International License/frmNewInternationalLicenseApplication.cs`
- `Licenses/ctrlDriverInternationalLicenseInfo.cs`
- `Applications/Local Driving License/frmManageLocalDrivingLicenseApplications.cs`
- `Applications/Local Driving License/Controls/ctrlDrivingLicenseApplicationInfo.cs`
- `Appointments/ctrlAddUpdateApppointment.cs`
- `Licenses/frmIssueDriverLicenseFirstTime.cs`

# Testing

### Validation Approach
Verify that all refactored direct lookup methods correctly retrieve the expected data from the database and that UI features function identically to before without runtime errors or missing fields.

### Key Scenarios
- **Manage International Licenses**:
  - Right-click row and select "Show Person License History" -> confirms correct person history opens using `clsDriver.GetPersonIDByDriverID`.
  - Right-click row and select "Show Person Info" -> confirms person details display correctly.
- **New International License Application**:
  - Search for a local license ID -> fees display accurately using direct fees lookup.
  - "Show License History" link opens the driver's person history using `clsDriver.GetPersonIDByDriverID(LocalLicense.DriverID)`.
  - Existing active international license displays the correct application ID via direct application ID lookup.
- **Manage Local Driving License Applications**:
  - Right-click and choose "Show Person License History" -> verifies person history opens directly without loading the full application entity.
- **Issue First Time License & Appointments**:
  - Verify appointment scheduling and license issuance compute fees and expiration dates accurately using direct lookup methods.

### Edge Cases
- Non-existent IDs passed to direct lookup methods return appropriate fallback values (`-1`, `0`, or `false`).
- Database null or missing records are safely handled without throwing uncaught exceptions.

# Delivery Steps

### ✓ Step 1: Implement DAL direct lookup methods
Add direct scalar lookup methods in DAL classes to retrieve IDs and specific fields directly via targeted SQL queries:
- Add `GetPersonIDByDriverID(int driverID)` in `DAL.DriversData` executing `SELECT PersonID FROM Drivers WHERE DriverID = @DriverID`.
- Add `GetApplicationIDByInternationalLicenseID(int internationalLicenseID)` in `DAL.InternationalLicensesData` executing `SELECT ApplicationID FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID`.
- Add `GetApplicantPersonIDByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)` in `DAL.LocalDrivingLicenseApplicationsData` joining `LocalDrivingLicenseApplications` and `Applications` to return `ApplicantPersonID`.
- Add `GetDefaultValidityLengthByID(int licenseClassID)` in `DAL.LicenseClassesData` to retrieve `DefaultValidityLength`.
- Add `GetTestTypeFeesByID(int testTypeID)` in `DAL.TestsTypeData` to retrieve `TestTypeFees`.

### ✓ Step 2: Implement Business Logic (BL) wrapper methods
Create clean static business logic wrapper methods in the corresponding BL classes:
- Add `public static int GetPersonIDByDriverID(int driverID)` in `BL.clsDriver`.
- Add `public static int GetApplicationIDByInternationalLicenseID(int internationalLicenseID)` in `BL.clsInternationalLicense`.
- Add `public static int GetApplicantPersonIDByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)` in `BL.clsLocalDrivingLicenseApplications`.
- Add `public static byte GetDefaultValidityLengthByID(int licenseClassID)` in `BL.clsLicenseClass`.
- Add `public static decimal GetTestTypeFees(enTestType testTypeID)` in `BL.clsTestType`.

### ✓ Step 3: Refactor UI layer to eliminate redundant DB trips
Refactor UI forms and controls to call the new direct lookup methods and avoid fetching full objects or navigating lazy-loaded properties:
- In `UI.Applications.International_License.frmManageInternationalLicesnseApplications`: replace `clsDriver.GetDriverByID(...).PersonID` with `clsDriver.GetPersonIDByDriverID(...)`.
- In `UI.Applications.International_License.frmNewInternationalLicenseApplication`: replace `LocalLicense.Driver.PersonID` with `clsDriver.GetPersonIDByDriverID(LocalLicense.DriverID)`, `clsInternationalLicense.GetInternationalLicenseByID(...).ApplicationID` with `clsInternationalLicense.GetApplicationIDByInternationalLicenseID(...)`, and application type fees lookup with `clsApplicationType.GetApplicationTypeFeesByApplicationType(...)`.
- In `UI.Licenses.ctrlDriverInternationalLicenseInfo`: replace `_InternationalLicense.Driver.PersonID` with `clsDriver.GetPersonIDByDriverID(_InternationalLicense.DriverID)`.
- In `UI.Applications.Local_Driving_License.frmManageLocalDrivingLicenseApplications`: replace loading the entire `clsLocalDrivingLicenseApplications` object with `clsLocalDrivingLicenseApplications.GetApplicantPersonIDByLocalDrivingLicenseAppID(id)`.
- In `UI.Applications.Local_Driving_License.Controls.ctrlDrivingLicenseApplicationInfo`: replace `localDrivingLicenseApplication.LicenseClass.Name` with enum description formatting `clsGlobal.GetEnumDescription(...)` to eliminate unnecessary database calls.
- In `UI.Appointments.ctrlAddUpdateApppointment`: update test type fee retrieval to use `clsTestType.GetTestTypeFees(TestTypeID)`.
- In `UI.Licenses.frmIssueDriverLicenseFirstTime`: use direct license class validity and fee methods instead of triggering `.LicenseClass` lazy loading.