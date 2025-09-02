using Microsoft.AspNetCore.Mvc;

[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create(Insuree insuree)
{
    if (ModelState.IsValid)
    {
        // Start with base quote
        decimal quote = 50m;

        // Calculate age from DateOfBirth
        int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
        if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

        // Age-based adjustments
        if (age <= 18)
        {
            quote += 100;
        }
        else if (age >= 19 && age <= 25)
        {
            quote += 50;
        }
        else // age >= 26
        {
            quote += 25;
        }

        // Car year adjustments
        if (insuree.CarYear < 2000)
        {
            quote += 25;
        }
        if (insuree.CarYear > 2015)
        {
            quote += 25;
        }

        // Car make/model adjustments
        if (insuree.CarMake.ToLower() == "porsche")
        {
            quote += 25;

            if (insuree.CarModel.ToLower() == "911 carrera")
            {
                quote += 25;
            }
        }

        // Speeding tickets
        quote += insuree.SpeedingTickets * 10;

        // DUI adjustment (25% increase)
        if (insuree.DUI)
        {
            quote *= 1.25m;
        }

        // Full coverage adjustment (50% increase)
        if (insuree.CoverageType) // Assuming true = full coverage
        {
            quote *= 1.5m;
        }

        // Assign calculated quote to the model
        insuree.Quote = quote;

        // Save to database
        db.Insurees.Add(insuree);
        db.SaveChanges();

        return RedirectToAction("Index");
    }

    return View(insuree);
}
public ActionResult Admin()
{
    // Fetch all insurees from the database
    var insurees = db.Insurees.ToList();
    return View(insurees);
}