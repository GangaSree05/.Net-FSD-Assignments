# FleetGo – MongoDB Assignment Answers

**Database:** `fleetgo_rental`  
**Collection:** `vehicles`  

## Section A – Database creation and insertion

### 1. Connect, inspect databases, select the database and create the collection
```javascript
// Connect to MongoDB
mongosh

// Display existing databases
show dbs

// Select database
use fleetgo_rental

// Create collection
db.createCollection("vehicles")

// Display collections
show collections
```
### 2. Insert V101 as a single document

```javascript
db.vehicles.insertOne({
    vehicleId: "V101",
    name: "Swift",
    category: "Hatchback",
    dailyRate: 1400,
    availableUnits: 6,
    active: true,

    branch: {
        code: "CHN-01",
        city: "Chennai"
    },

    specifications: {
        seats: 5,
        fuel: "Petrol",
        transmission: "Manual"
    },

    tags: ["budget", "city"],

    pickupSlots: [
        { shift: "Morning", units: 4 },
        { shift: "Evening", units: 2 }
    ],

    insuranceIncluded: true,

    createdAt: new Date("2026-12-01T00:00:00Z")
})
```

### 3. Insert V102 through V110 in one multi-document operation

```javascript
db.vehicles.insertMany([
  {
    vehicleId: "V102",
    name: "Baleno",
    category: "Hatchback",
    dailyRate: 1600,
    availableUnits: 4,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
    tags: ["budget", "city"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 4 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V103",
    name: "City",
    category: "Sedan",
    dailyRate: 2200,
    availableUnits: 3,
    active: true,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
    tags: ["business", "city"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 1 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V104",
    name: "Verna",
    category: "Sedan",
    dailyRate: 2400,
    availableUnits: 0,
    active: false,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
    tags: ["business", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 0 }
    ],
    insuranceIncluded: false,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V105",
    name: "Creta",
    category: "SUV",
    dailyRate: 2800,
    availableUnits: 5,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 5, fuel: "Diesel", transmission: "Automatic" },
    tags: ["family", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 3 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V106",
    name: "Seltos",
    category: "SUV",
    dailyRate: 2800,
    availableUnits: 2,
    active: true,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Diesel", transmission: "Manual" },
    tags: ["family", "business"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V107",
    name: "Innova",
    category: "Van",
    dailyRate: 3800,
    availableUnits: 4,
    active: true,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 7, fuel: "Diesel", transmission: "Automatic" },
    tags: ["family", "airport"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V108",
    name: "Ertiga",
    category: "Van",
    dailyRate: 2600,
    availableUnits: 1,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 7, fuel: "Petrol", transmission: "Manual" },
    tags: ["family", "budget"],
    pickupSlots: [
      { shift: "Morning", units: 1 },
      { shift: "Evening", units: 0 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V109",
    name: "Nexon EV",
    category: "SUV",
    dailyRate: 3000,
    availableUnits: 3,
    active: true,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
    tags: ["eco", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 1 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V110",
    name: "Tiago EV",
    category: "Hatchback",
    dailyRate: 1800,
    availableUnits: 0,
    active: false,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
    tags: ["eco", "budget"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 0 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  }
])
```

### 4. Display all documents, count documents and retrieve V105

```javascript
// Display all documents
db.vehicles.find()

// Display total document count
db.vehicles.countDocuments()

// Retrieve V105 alone
db.vehicles.findOne({ vehicleId: "V105" })
```
---

## Section B – CRUD read operations and filters

Complete this section before performing updates or deletions.

### 5. SUV vehicles and vehicles not in SUV category

```javascript
// Vehicles belonging to SUV category
db.vehicles.find({
    category: { $eq: "SUV" }
})

// Vehicles not belonging to SUV category
db.vehicles.find({
    category: { $ne: "SUV" }
})
```

### 6. Daily rate greater than ₹2,400 and at least ₹2,800

```javascript
// Greater than 2400
db.vehicles.find({
    dailyRate: { $gt: 2400 }
})

// Greater than or equal to 2800
db.vehicles.find({
    dailyRate: { $gte: 2800 }
})
```

### 7. Fewer than three available units and at most one unit

```javascript
// Fewer than 3 units
db.vehicles.find({
    availableUnits: { $lt: 3 }
})

// At most 1 unit
db.vehicles.find({
    availableUnits: { $lte: 1 }
})
```

### 8. Daily rate between ₹1,600 and ₹2,800 inclusive

```javascript
db.vehicles.find({
  dailyRate: { $gte: 1600, $lte: 2800 }
})
```

### 9. Hatchback or Sedan, and vehicles outside both categories

```javascript
// Hatchback or Sedan
db.vehicles.find({
    category: {
        $in: ["Hatchback", "Sedan"]
    }
})

// Outside Hatchback and Sedan
db.vehicles.find({
    category: {
        $nin: ["Hatchback", "Sedan"]
    }
})
```

### 10. Active vehicles, rate not above ₹2,800 and at least two units – explicit AND

```javascript
db.vehicles.find({
  $and: [
    { active: true },
    { dailyRate: { $lte: 2800 } },
    { availableUnits: { $gte: 2 } }
  ]
})
```

### 11. Inactive vehicles or rate below ₹1,500 – OR

```javascript
db.vehicles.find({
  $or: [
    { active: false },
    { dailyRate: { $lt: 1500 } }
  ]
})
```

### 12. Names starting with “s” ignoring case, and names ending in “EV”

```javascript
// Names starting with S 
db.vehicles.find({
    name: { $regex: /^s/i }
})

// Names ending with EV
db.vehicles.find({
    name: { $regex: /EV$/ }
})
```

### 13. Documents where insuranceIncluded exists and where it is absent

```javascript
// Insurance field exists
db.vehicles.find({
    insuranceIncluded: { $exists: true }
})

// Insurance field is absent
db.vehicles.find({
    insuranceIncluded: { $exists: false }
})

// Insurance explicitly set to false
db.vehicles.find({
    insuranceIncluded: false
})
```
---

## Section C – Embedding and arrays

### 14. Vehicles offered by the Chennai branch; return ID, name and branch only

```javascript
db.vehicles.find(
  { "branch.city": "Chennai" },
  { _id: 0, vehicleId: 1, name: 1, branch: 1 }
)
```

### 15. At least seven seats and Automatic transmission

```javascript
db.vehicles.find({
  "specifications.seats": { $gte: 7 },
  "specifications.transmission": "Automatic"
})
```

### 16. Electric vehicles with at least one available unit, sorted by rate ascending

```javascript
db.vehicles.find({
  "specifications.fuel": "Electric",
  availableUnits: { $gte: 1 }
}).sort({ dailyRate: 1 })
```

### 17. Vehicles tagged “family”; then vehicles tagged with both “family” and “premium”

```javascript
// Vehicles containing family tag
db.vehicles.find({
    tags: "family"
})

// Vehicles containing both family and premium
db.vehicles.find({
    tags: {
        $all: ["family", "premium"]
    }
})
```

### 18. Vehicles containing at least one of “eco”, “budget” or “airport”

```javascript
db.vehicles.find({
  tags: { $in: ["eco", "budget", "airport"] }
})
```

### 19. Morning pickup slot with at least one unit available

```javascript
db.vehicles.find({
  pickupSlots: {
    $elemMatch: {
      shift: "Morning",
      units: { $gte: 1 }
    }
  }
})
```

### 20. Evening pickup slot with at least two units

```javascript
db.vehicles.find({
  pickupSlots: {
    $elemMatch: {
      shift: "Evening",
      units: { $gte: 2 }
    }
  }
})
```
---

## Section D – Projection, sorting and pagination

### 21. Only vehicleId, name and dailyRate for active vehicles; hide _id

```javascript
db.vehicles.find(
  { active: true },
  { _id: 0, vehicleId: 1, name: 1, dailyRate: 1 }
)
```

### 22. All fields except tags and pickupSlots; keep _id

```javascript
db.vehicles.find(
  {},
  { tags: 0, pickupSlots: 0 }
)
```

### 23. Name, branch.city and specifications.seats for vehicles with at least three units

```javascript
db.vehicles.find(
  { availableUnits: { $gte: 3 } },
  {
    _id: 0,
    name: 1,
    "branch.city": 1,
    "specifications.seats": 1
  }
)
```

### 24. Active vehicles sorted by dailyRate descending and vehicleId ascending

```javascript
db.vehicles.find({ active: true })
  .sort({ dailyRate: -1, vehicleId: 1 })
```

### 25. Three cheapest currently rentable models

```javascript
db.vehicles.find(
  {
    active: true,
    availableUnits: { $gt: 0 }
  },
  {
    _id: 0,
    vehicleId: 1,
    name: 1,
    dailyRate: 1,
    availableUnits: 1
  }
).sort({ dailyRate: 1, vehicleId: 1 }).limit(3)
```

### 26. Page size three: page 1 and page 2 of active vehicles

```javascript
// Page 1
db.vehicles.find({ active: true })
  .sort({ dailyRate: 1, vehicleId: 1 })
  .skip(0)
  .limit(3)

// Page 2
db.vehicles.find({ active: true })
  .sort({ dailyRate: 1, vehicleId: 1 })
  .skip(3)
  .limit(3)
```
---

## Section E – Update, replacement and upsert

### 27. Update V103 dailyRate and V105 transmission

```javascript
// Preview
db.vehicles.findOne({ vehicleId: "V103" })

// Update V103 without replacing the document
db.vehicles.updateOne(
  { vehicleId: "V103" },
  { $set: { dailyRate: 2350 } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V103" })

// Preview
db.vehicles.findOne({ vehicleId: "V105" })

// Update a nested field
db.vehicles.updateOne(
  { vehicleId: "V105" },
  { $set: { "specifications.transmission": "Manual" } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V105" })
```

### 28. Deactivate all Coimbatore vehicles, verify, then reactivate

```javascript
// Preview all matching records
db.vehicles.find({ "branch.city": "Coimbatore" })

// Deactivate
db.vehicles.updateMany(
  { "branch.city": "Coimbatore" },
  { $set: { active: false } }
)

// Verify
db.vehicles.find(
  { "branch.city": "Coimbatore" },
  { vehicleId: 1, name: 1, active: 1 }
)

// Reactivate the same branch records
db.vehicles.updateMany(
  { "branch.city": "Coimbatore" },
  { $set: { active: true } }
)

// Verify
db.vehicles.find(
  { "branch.city": "Coimbatore" },
  { vehicleId: 1, name: 1, active: 1 }
)
```

### 29. Increase V101 availableUnits by two, then conditionally reduce by one

```javascript
// Preview
db.vehicles.findOne({ vehicleId: "V101" })

// Increase by two
db.vehicles.updateOne(
  { vehicleId: "V101" },
  { $inc: { availableUnits: 2 } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V101" })

// Decrease by one only when the current value is at least one
db.vehicles.updateOne(
  {
    vehicleId: "V101",
    availableUnits: { $gte: 1 }
  },
  { $inc: { availableUnits: -1 } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V101" })
```

### 30. Append/remove tags and remove the insurance field

```javascript
// Preview V107
db.vehicles.findOne({ vehicleId: "V107" })

// Append weekend without replacing the existing tags
db.vehicles.updateOne(
  { vehicleId: "V107" },
  { $push: { tags: "weekend" } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V107" })

// Preview V108
db.vehicles.findOne({ vehicleId: "V108" })

// Remove budget from the tags array
db.vehicles.updateOne(
  { vehicleId: "V108" },
  { $pull: { tags: "budget" } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V108" })

// Preview V104
db.vehicles.findOne({ vehicleId: "V104" })

// Remove only insuranceIncluded
db.vehicles.updateOne(
  { vehicleId: "V104" },
  { $unset: { insuranceIncluded: "" } }
)

// Verify
db.vehicles.findOne({ vehicleId: "V104" })
```

### 31. Replace the entire V110 document while preserving its _id

```javascript
// Preview existing V110
db.vehicles.findOne({
    vehicleId: "V110"
})

// Replace entire document
db.vehicles.replaceOne(
    { vehicleId: "V110" },
    {
        vehicleId: "V110",
        name: "Tiago EV Plus",
        category: "Hatchback",
        dailyRate: 1950,
        availableUnits: 2,
        active: true,

        branch: {
            code: "CHN-01",
            city: "Chennai"
        },

        specifications: {
            seats: 5,
            fuel: "Electric",
            transmission: "Automatic"
        },

        tags: ["eco", "city"],

        pickupSlots: [
            { shift: "Morning", units: 1 },
            { shift: "Evening", units: 1 }
        ],

        createdAt: new Date("2026-12-01T00:00:00Z")
    }
)

// Verify replacement
db.vehicles.findOne({
    vehicleId: "V110"
})
```

### 32. Upsert V111, then run the upsert again with dailyRate ₹2,000

```javascript
// First upsert: inserts V111 if it does not exist
db.vehicles.updateOne(
  { vehicleId: "V111" },
  {
    $set: {
      name: "Aura",
      category: "Sedan",
      dailyRate: 1900,
      availableUnits: 2,
      active: true,
      branch: { code: "CBE-01", city: "Coimbatore" },
      specifications: {
        seats: 5,
        fuel: "Petrol",
        transmission: "Manual"
      },
      tags: ["budget", "city"],
      pickupSlots: [
        { shift: "Morning", units: 1 },
        { shift: "Evening", units: 1 }
      ],
      insuranceIncluded: true
    },
    $setOnInsert: {
      createdAt: new Date()
    }
  },
  { upsert: true }
)

// Check the inserted record and note its createdAt
db.vehicles.findOne({ vehicleId: "V111" })

// Second run: update the rate; createdAt remains unchanged
db.vehicles.updateOne(
  { vehicleId: "V111" },
  {
    $set: {
      name: "Aura",
      category: "Sedan",
      dailyRate: 2000,
      availableUnits: 2,
      active: true,
      branch: { code: "CBE-01", city: "Coimbatore" },
      specifications: {
        seats: 5,
        fuel: "Petrol",
        transmission: "Manual"
      },
      tags: ["budget", "city"],
      pickupSlots: [
        { shift: "Morning", units: 1 },
        { shift: "Evening", units: 1 }
      ],
      insuranceIncluded: true
    },
    $setOnInsert: {
      createdAt: new Date()
    }
  },
  { upsert: true }
)

// Verify one record and the final rate/date
db.vehicles.find({ vehicleId: "V111" })
db.vehicles.countDocuments({ vehicleId: "V111" })
```

---

## Section F – Deletion and evidence

### 33. Preview and delete discontinued V104

```javascript
// Preview
db.vehicles.findOne({ vehicleId: "V104" })

// Delete one matching document
db.vehicles.deleteOne({ vehicleId: "V104" })

// Verify it no longer exists
db.vehicles.findOne({ vehicleId: "V104" })
```

The verification should return `null`.

### 34. Preview V102 and V106, then delete both in one operation

```javascript
// Preview both records
db.vehicles.find({
  vehicleId: { $in: ["V102", "V106"] }
})

// Delete the two matching records
db.vehicles.deleteMany({
  vehicleId: { $in: ["V102", "V106"] }
})

// Verify neither remains
db.vehicles.find({
  vehicleId: { $in: ["V102", "V106"] }
})
```

The verification query should return no documents. The filter is targeted and is not empty.

### 35. Final document count and verification

```javascript
// Final count
db.vehicles.countDocuments()

// Verify all required updated records
db.vehicles.find({
  vehicleId: {
    $in: ["V101", "V103", "V105", "V107", "V108", "V110", "V111"]
  }
}).sort({ vehicleId: 1 })

// Confirm deleted records are absent
db.vehicles.find({
  vehicleId: { $in: ["V102", "V104", "V106"] }
})
```
