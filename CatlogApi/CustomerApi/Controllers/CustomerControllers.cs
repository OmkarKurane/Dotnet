using CatalogApi.Entities;
using CatalogApi.Repositories;
using CatalogApi.Services;
using Microsoft.AspNetCore.Mvc;
namespace CatalogApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CustomerController:ControllerBase
{


    private ICustomerServices _services;
    public CustomerController(ICustomerServices svc)
    {
        this._services=svc;
    }

    [HttpGet]
   public async Task<ActionResult<List<Customer>>> GetAll(CancellationToken cancellationToken)
    {
        List<Customer> customers= await  _services.GetAllCustomersAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetByID(int id,CancellationToken cancellationToken)
    {
        
        Customer customers= await _services.GetCustomerByIdAsync(id,cancellationToken);
        if(customers==null)
        {
            return NotFound("Customer Not Found");
        }
        return Ok(customers);
    }

    [HttpPost]
    public async Task<ActionResult <Customer>> Create(Customer customers,CancellationToken cancellationToken)
    {
       await this._services.CreateAsync(customers,cancellationToken);
       
        return CreatedAtAction(nameof(GetByID),new{id=customers.CustomerId},customers);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id,Customer customers,CancellationToken cancellationToken)
    {
        if(id!=customers.CustomerId)
        {
            return BadRequest("Customer ID Mismatch");
        }
    
        bool result=await _services.UpdateAsync(id,customers,cancellationToken);
        if(!result)
        {
            return NotFound("Customer Not Found");
        }
        return Ok("Customer Update Successfully");
    }

    [HttpDelete("{id}")]

    public async Task <IActionResult> Delete(int id,CancellationToken cancellationToken)
    {
    
       bool result= await _services.DeleteAsync(id,cancellationToken);
        if(!result)
        {
            return NotFound("Product not found");
        }
        return Ok("Customer Delete Successfully");
    }
}