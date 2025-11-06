using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Domain;
using System.Diagnostics;

namespace API.Controllers;


public class ActivitiesController(AppDbContext context): BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<MyActivity>>> GetActivities()
    {
        return await context.Activities.ToListAsync();
    }
    //Στείλε το query στη βάση τώρα και δώσε μου μια λίστα με τα αποτελέσματα, χωρίς να κολλήσει η εφαρμογή.”
    [HttpGet("{id}")]
    public async Task<ActionResult<MyActivity>> GetActivityDetail(string id)
    {
        var activity = await context.Activities.FindAsync(id);
        if (activity == null) return NotFound();
        return activity;
    }
}
    

