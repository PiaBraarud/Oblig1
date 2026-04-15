using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oblig1.Data;
using System;
using System.Linq;

namespace Oblig1.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new Oblig1Context(
            serviceProvider.GetRequiredService<
                DbContextOptions<Oblig1Context>>()))
        {
            if (!context.Students.Any())
            {
                
                for (int i = 1; i <= 30; i++)
                {
                    context.Students.Add(new Student
                    {
                        FirstName = "student" + i,
                        LastName = null,
                        StudentNumber = (1000 + i).ToString(),
                        HasActiveLoan = false
                    });
                }
                context.SaveChanges();
            }

            if (!context.Devices.Any())
            {
                context.Devices.AddRange(
                    new Device
                    {
                        Name = "Raspberry Pi 4",
                        DeviceType = "SBC",
                        ModelName = "RPi 4 Model B",
                        Specifications = "4GB RAM, Quad-core Cortex-A72",
                        IsAvailable = true
                    },
                    new Device
                    {
                        Name = "STM32 Discovery Board",
                        DeviceType = "Microcontroller",
                        ModelName = "STM32F407",
                        Specifications = "ARM Cortex-M4, 168 MHz",
                        IsAvailable = true
                    },
                    new Device
                    {
                        Name = "USB Ethernet Adapter",
                        DeviceType = "Network adapter",
                        ModelName = "AWUS036AXML",
                        Specifications = "USB 3.0 to Gigabit Ethernet",
                        IsAvailable = true
                    }
                );

                context.SaveChanges();
            }
    }


    }
}