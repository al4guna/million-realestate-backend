using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using Million.RealEstate.Domain.Entities;
using Million.RealEstate.Infrastructure.Persistence;

namespace Million.RealEstate.Infrastructure.Seed;

/// <summary>
/// Provides database seeding functionality for initial data population.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Seeds the database with sample owners and properties if the collections are empty.
    /// </summary>
    /// <param name="context">The MongoDB context.</param>
    public static async Task SeedAsync(MongoDbContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        // Check if Properties collection is empty
        var propertiesCount = await context.Properties.CountDocumentsAsync(FilterDefinition<Property>.Empty);
        if (propertiesCount > 0)
        {
            return; // Database already seeded
        }
        
        
        // Check if Owners collection is empty and seed owners
        var ownersCount = await context.Owners.CountDocumentsAsync(FilterDefinition<Owner>.Empty);
        List<Owner> owners;
        
        try
        {
            if (ownersCount == 0)
            {
                owners = CreateSampleOwners();

                await context.Owners.InsertManyAsync(
                    owners,
                    new InsertManyOptions { IsOrdered = true }
                );

                Console.WriteLine($"✅ Inserted {owners.Count} owners successfully.");
            }
            else
            {
                owners = await context.Owners.Find(FilterDefinition<Owner>.Empty).ToListAsync();
                Console.WriteLine($"ℹ️ Found {ownersCount} existing owners, reusing them.");
            }

            // Create and insert sample properties
            var properties = CreateSampleProperties(owners);

            await context.Properties.InsertManyAsync(
                properties,
                new InsertManyOptions { IsOrdered = true }
            );

            await context.Properties.CountDocumentsAsync(FilterDefinition<Property>.Empty);
        }
        catch (MongoWriteException mwx)
        {
            Console.WriteLine($"❌ Mongo write error: {mwx.Message}");
            Console.WriteLine($"📦 Using database: {context.DatabaseName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Unexpected error while seeding: {ex.Message}");
            Console.WriteLine($"📦 Using database: {context.DatabaseName}");
        }

    }

    /// <summary>
    /// Creates a list of sample owners.
    /// </summary>
    /// <returns>A list of sample owners.</returns>
    private static List<Owner> CreateSampleOwners()
    {
        return new List<Owner>
        {
            new Owner
            {
                IdOwner = Guid.Parse("a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d"),
                Name = "John Anderson",
                Address = "123 Oak Street, New York, NY 10001",
                Photo = "https://cdn.millionluxury.com/owners/john-anderson.jpg",
                Birthday = new DateTime(1975, 5, 15)
            },
            new Owner
            {
                IdOwner = Guid.Parse("b2c3d4e5-f6a7-4b5c-9d0e-1f2a3b4c5d6e"),
                Name = "Maria Rodriguez",
                Address = "456 Palm Avenue, Miami, FL 33101",
                Photo = "https://cdn.millionluxury.com/owners/maria-rodriguez.jpg",
                Birthday = new DateTime(1982, 8, 22)
            },
            new Owner
            {
                IdOwner = Guid.Parse("c3d4e5f6-a7b8-4c5d-0e1f-2a3b4c5d6e7f"),
                Name = "David Chen",
                Address = "789 Market Street, San Francisco, CA 94102",
                Photo = "https://cdn.millionluxury.com/owners/david-chen.jpg",
                Birthday = new DateTime(1968, 12, 10)
            }
        };
    }

    /// <summary>
    /// Creates a list of sample properties distributed among the provided owners.
    /// </summary>
    /// <param name="owners">The list of owners to associate with properties.</param>
    /// <returns>A list of sample properties.</returns>
    private static List<Property> CreateSampleProperties(List<Owner> owners)
    {
        var imageUrl = "https://cdn.millionluxury.com/image-resizing?image=https://static.millionluxury.com/spinfile/Spin/Data/Estate/IMG/b2e9b431-a6f5-4468-91d5-9e5168a4dee4.jpg?v=747&width=672&height=824";

        var properties = new List<Property>
        {
            // Property 1 - Owner: John Anderson
            new Property
            {
                IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                Name = "Luxury Penthouse Manhattan",
                Address = "432 Park Avenue, New York, NY 10022",
                Price = 12500000.00m,
                CodeInternal = "NYC-PH-001",
                Year = 2019,
                IdOwner = owners[0].IdOwner,
                OwnerName = owners[0].Name,
                Images = new List<PropertyImage>
                {
                    new PropertyImage
                    {
                        IdPropertyImage = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                        File = imageUrl,
                        Enabled = true
                    }
                },
                Traces = new List<PropertyTrace>
                {
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                        DateSale = new DateTime(2019, 6, 15),
                        Name = "Initial Purchase",
                        Value = 11000000.00m,
                        Tax = 550000.00m
                    },
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                        DateSale = new DateTime(2021, 3, 20),
                        Name = "Property Valuation",
                        Value = 12500000.00m,
                        Tax = 625000.00m
                    }
                }
            },

            // Property 2 - Owner: John Anderson
            new Property
            {
                IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                Name = "Modern Townhouse Brooklyn",
                Address = "88 Williamsburg Street, Brooklyn, NY 11211",
                Price = 3250000.00m,
                CodeInternal = "BKN-TH-002",
                Year = 2020,
                IdOwner = owners[0].IdOwner,
                OwnerName = owners[0].Name,
                Images = new List<PropertyImage>
                {
                    new PropertyImage
                    {
                        IdPropertyImage = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                        File = imageUrl,
                        Enabled = true
                    }
                },
                Traces = new List<PropertyTrace>
                {
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                        DateSale = new DateTime(2020, 9, 10),
                        Name = "Initial Purchase",
                        Value = 3000000.00m,
                        Tax = 150000.00m
                    }
                }
            },

            // Property 3 - Owner: Maria Rodriguez
            new Property
            {
                IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                Name = "Beachfront Villa Miami",
                Address = "1500 Ocean Drive, Miami Beach, FL 33139",
                Price = 8750000.00m,
                CodeInternal = "MIA-VL-003",
                Year = 2018,
                IdOwner = owners[1].IdOwner,
                OwnerName = owners[1].Name,
                Images = new List<PropertyImage>
                {
                    new PropertyImage
                    {
                        IdPropertyImage = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                        File = imageUrl,
                        Enabled = true
                    }
                },
                Traces = new List<PropertyTrace>
                {
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                        DateSale = new DateTime(2018, 4, 25),
                        Name = "Initial Purchase",
                        Value = 7500000.00m,
                        Tax = 375000.00m
                    },
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                        DateSale = new DateTime(2022, 11, 5),
                        Name = "Renovation Appraisal",
                        Value = 8750000.00m,
                        Tax = 437500.00m
                    }
                }
            },

            // Property 4 - Owner: Maria Rodriguez
            new Property
            {
                IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                Name = "Downtown Condo Miami",
                Address = "900 Brickell Key Drive, Miami, FL 33131",
                Price = 1850000.00m,
                CodeInternal = "MIA-CD-004",
                Year = 2021,
                IdOwner = owners[1].IdOwner,
                OwnerName = owners[1].Name,
                Images = new List<PropertyImage>
                {
                    new PropertyImage
                    {
                        IdPropertyImage = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                        File = imageUrl,
                        Enabled = true
                    }
                },
                Traces = new List<PropertyTrace>
                {
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                        DateSale = new DateTime(2021, 7, 18),
                        Name = "Initial Purchase",
                        Value = 1850000.00m,
                        Tax = 92500.00m
                    }
                }
            },

            // Property 5 - Owner: David Chen
            new Property
            {
                IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                Name = "Victorian House San Francisco",
                Address = "2500 Pacific Heights, San Francisco, CA 94115",
                Price = 6200000.00m,
                CodeInternal = "SF-VH-005",
                Year = 1895,
                IdOwner = owners[2].IdOwner,
                OwnerName = owners[2].Name,
                Images = new List<PropertyImage>
                {
                    new PropertyImage
                    {
                        IdPropertyImage = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                        File = imageUrl,
                        Enabled = true
                    }
                },
                Traces = new List<PropertyTrace>
                {
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                        DateSale = new DateTime(2017, 2, 14),
                        Name = "Initial Purchase",
                        Value = 5200000.00m,
                        Tax = 260000.00m
                    },
                    new PropertyTrace
                    {
                        IdPropertyTrace = Guid.NewGuid(),
                        IdProperty = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                        DateSale = new DateTime(2023, 5, 30),
                        Name = "Historic Restoration Appraisal",
                        Value = 6200000.00m,
                        Tax = 310000.00m
                    }
                }
            }
        };

        return properties;
    }
}
