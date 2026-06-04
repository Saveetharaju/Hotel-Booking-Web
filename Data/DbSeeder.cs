using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelBookingApi.Models;
using HotelBookingApi.Services;

namespace HotelBookingApi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // For development / seed updates:
            // If the database has hotels but is missing our new hotels, we can drop and recreate the database to ensure clean seeding.
            if (await context.Hotels.AnyAsync() && !await context.Hotels.AnyAsync(h => h.Name == "Blanket Hotel & Spa"))
            {
                await context.Database.EnsureDeletedAsync();
            }

            // Ensure Database is Created
            await context.Database.EnsureCreatedAsync();

            // 1. Seed Roles
            if (!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { Id = 1, Name = "Admin" },
                    new Role { Id = 2, Name = "Customer" }
                };
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            // 2. Seed Users
            if (!await context.Users.AnyAsync())
            {
                var users = new List<User>
                {
                    new User
                    {
                        Username = "admin",
                        Email = "admin@hotelbooking.com",
                        PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                        RoleId = 1,
                        Name = "Administrator",
                        Phone = "+919876543210",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Username = "customer",
                        Email = "customer@gmail.com",
                        PasswordHash = PasswordHasher.HashPassword("Customer@123"),
                        RoleId = 2,
                        Name = "John Doe",
                        Phone = "+919876543211",
                        CreatedAt = DateTime.UtcNow
                    }
                };
                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }

            // 3. Seed Amenities
            if (!await context.Amenities.AnyAsync())
            {
                var amenities = new List<Amenity>
                {
                    new Amenity { Id = 1, Name = "Free Wi-Fi", Icon = "wifi" },
                    new Amenity { Id = 2, Name = "Swimming Pool", Icon = "droplet" },
                    new Amenity { Id = 3, Name = "Fitness Center", Icon = "activity" },
                    new Amenity { Id = 4, Name = "Free Parking", Icon = "car" },
                    new Amenity { Id = 5, Name = "Restaurant", Icon = "utensils" },
                    new Amenity { Id = 6, Name = "24-Hour Front Desk", Icon = "clock" },
                    new Amenity { Id = 7, Name = "Room Service", Icon = "concierge-bell" },
                    new Amenity { Id = 8, Name = "Air Conditioning", Icon = "wind" },
                    new Amenity { Id = 9, Name = "Spa & Wellness", Icon = "sparkles" },
                    new Amenity { Id = 10, Name = "Pet Friendly", Icon = "heart" }
                };
                await context.Amenities.AddRangeAsync(amenities);
                await context.SaveChangesAsync();
            }

            // 4. Seed Indian Hotels and Rooms
            if (!await context.Hotels.AnyAsync())
            {
                var hotels = new List<Hotel>
                {
                    new Hotel
                    {
                        Name = "The Taj Mahal Palace",
                        Description = "Mumbai's iconic landmark hotel overlooking the majestic Gateway of India. Featuring luxury sea-view rooms, 9 fine-dining restaurants, an outdoor swimming pool, and the exquisite Jiva Spa.",
                        Address = "Apollo Bandar, Colaba",
                        City = "Mumbai",
                        State = "Maharashtra",
                        Country = "India",
                        Rating = 4.9m,
                        ContactNumber = "+912266653366",
                        Email = "tmhresv.bom@tajhotels.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Taj Exotica Resort & Spa",
                        Description = "A Mediterranean-inspired luxury resort in South Goa, set amidst 56 acres of lush gardens. Boasts beachfront access, a golf course, specialized seafood dining, and premium villas.",
                        Address = "Calwaddo, Benaulim Beach",
                        City = "Goa",
                        State = "Goa",
                        Country = "India",
                        Rating = 4.7m,
                        ContactNumber = "+918326683333",
                        Email = "exotica.goa@tajhotels.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "The Leela Palace New Delhi",
                        Description = "Situated in Diplomatic Enclave, this luxury palace combines traditional royal Indian hospitality with modern grandeur. Features a rooftop temperature-controlled pool and multiple award-winning dining outlets.",
                        Address = "Diplomatic Enclave, Chanakyapuri",
                        City = "New Delhi",
                        State = "Delhi",
                        Country = "India",
                        Rating = 4.8m,
                        ContactNumber = "+911139501234",
                        Email = "reservations@theleela.com",
                        ImageUrl = "/images/hotel3.jpg"
                    },
                    new Hotel
                    {
                        Name = "JW Marriott Hotel Bengaluru",
                        Description = "Located in the heart of Bengaluru next to UB City. Offering upscale rooms overlooking Cubbon Park, a luxury wellness spa, heated outdoor pool, and an array of premium international cuisines.",
                        Address = "24/1 Vittal Mallya Road",
                        City = "Bengaluru",
                        State = "Karnataka",
                        Country = "India",
                        Rating = 4.6m,
                        ContactNumber = "+918067189999",
                        Email = "jw.blr.resv@marriott.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Caravela Beach Resort",
                        Description = "A beachfront family resort on the white sands of Varca Beach in South Goa. Features private balconies with ocean views, a 9-hole golf course, and a poolside swim-up bar.",
                        Address = "Varca Beach, Salcete",
                        City = "Goa",
                        State = "Goa",
                        Country = "India",
                        Rating = 4.5m,
                        ContactNumber = "+918326695000",
                        Email = "reservations@caravelabeachresort.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "Taj Falaknuma Palace",
                        Description = "A luxurious palace hotel perched 2,000 feet above Hyderabad, offering royal heritage experiences, manicured gardens, and classic Italian design.",
                        Address = "Engine Bowli, Falaknuma",
                        City = "Hyderabad",
                        State = "Telangana",
                        Country = "India",
                        Rating = 4.9m,
                        ContactNumber = "+914066298585",
                        Email = "falaknuma.hyderabad@tajhotels.com",
                        ImageUrl = "/images/hotel3.jpg"
                    },
                    new Hotel
                    {
                        Name = "Rambagh Palace",
                        Description = "Known as the 'Jewel of Jaipur', this former residence of the Maharaja of Jaipur features heritage rooms, rich textures, and majestic gardens.",
                        Address = "Bhawani Singh Road",
                        City = "Jaipur",
                        State = "Rajasthan",
                        Country = "India",
                        Rating = 4.9m,
                        ContactNumber = "+911412385090",
                        Email = "rambagh.jaipur@tajhotels.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Taj Lake Palace",
                        Description = "An iconic floating palace of white marble located in the middle of Lake Pichola. Accessible only by boat, offering stunning lake views and royal Butler service.",
                        Address = "Lake Pichola",
                        City = "Udaipur",
                        State = "Rajasthan",
                        Country = "India",
                        Rating = 4.9m,
                        ContactNumber = "+912942428800",
                        Email = "lakepalace.udaipur@tajhotels.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "ITC Grand Chola",
                        Description = "A massive luxury hotel designed to pay tribute to Chola dynasty architecture. Offering multiple swimming pools, world-renowned restaurants, and opulent rooms.",
                        Address = "63 Mount Road, Guindy",
                        City = "Chennai",
                        State = "Tamil Nadu",
                        Country = "India",
                        Rating = 4.8m,
                        ContactNumber = "+914422200000",
                        Email = "reservations.itcgrandchola@itchotels.in",
                        ImageUrl = "/images/hotel3.jpg"
                    },
                    new Hotel
                    {
                        Name = "Grand Hyatt Bolgatty",
                        Description = "A waterfront resort located on Bolgatty Island in Kochi, overlooking the Vembanad Lake. Includes a grand convention center, luxury spa, and modern amenities.",
                        Address = "Mulavukad, Bolgatty Island",
                        City = "Kochi",
                        State = "Kerala",
                        Country = "India",
                        Rating = 4.7m,
                        ContactNumber = "+914842661234",
                        Email = "kochi.grand@hyatt.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Savoy - IHCL SeleQtions",
                        Description = "A charming colonial-era heritage hotel nestled in the hills of Ooty. Features cozy fireplaces, English afternoon tea, and lush green lawns.",
                        Address = "77 Sylks Road",
                        City = "Ooty",
                        State = "Tamil Nadu",
                        Country = "India",
                        Rating = 4.6m,
                        ContactNumber = "+914232244100",
                        Email = "savoy.ooty@tajhotels.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "Blanket Hotel & Spa",
                        Description = "A luxurious five-star resort nestled by the Attukad waterfalls, surrounded by tea gardens and misty hills. Features a wellness spa, an infinity pool, and guided tea plantation tours.",
                        Address = "Attukad Waterfall Road",
                        City = "Munnar",
                        State = "Kerala",
                        Country = "India",
                        Rating = 4.8m,
                        ContactNumber = "+914865263500",
                        Email = "reservations@blanketmunnar.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "The Tamara Coorg",
                        Description = "A luxury eco-resort spread across a 180-acre organic coffee plantation, perched on the cliffs of Kabbinakad. Offering private cottage decks overlooking the valley, outdoor yoga, and premium dining.",
                        Address = "Kabbinakad Estate, Yevakapadi",
                        City = "Coorg",
                        State = "Karnataka",
                        Country = "India",
                        Rating = 4.9m,
                        ContactNumber = "+918071077700",
                        Email = "reservations.coorg@thetamara.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Palais de Mahé - CGH Earth",
                        Description = "A boutique heritage hotel in the French Quarter of Pondicherry. Featuring French colonial architecture, high ceilings, a courtyard pool, and traditional French-Tamil fusion cuisine.",
                        Address = "4 Rue de la Bussy",
                        City = "Pondicherry",
                        State = "Puducherry",
                        Country = "India",
                        Rating = 4.7m,
                        ContactNumber = "+914132332201",
                        Email = "palaisdemahe@cghearth.com",
                        ImageUrl = "/images/hotel3.jpg"
                    },
                    new Hotel
                    {
                        Name = "Grand Mercure Mysore",
                        Description = "A premium upscale hotel situated in the historic city of Mysore, close to the Mysore Palace. Features a rooftop swimming pool, fine-dining restaurants, and views of the Chamundi Hills.",
                        Address = "2203 Nelson Mandela Road",
                        City = "Mysore",
                        State = "Karnataka",
                        Country = "India",
                        Rating = 4.6m,
                        ContactNumber = "+918214002100",
                        Email = "h9305-re@accor.com",
                        ImageUrl = "/images/hotel1.jpg"
                    }
                };

                await context.Hotels.AddRangeAsync(hotels);
                await context.SaveChangesAsync();

                // Get saved hotels
                var tajMumbai = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Taj Mahal Palace"));
                var tajGoa = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Taj Exotica"));
                var leelaDelhi = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Leela Palace"));
                var jwMarriottBlr = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("JW Marriott"));
                var caravelaGoa = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Caravela"));
                var falaknumaHyd = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Falaknuma"));
                var rambaghJaipur = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Rambagh"));
                var lakePalaceUdaipur = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Lake Palace"));
                var grandCholaChennai = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Grand Chola"));
                var grandHyattKochi = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Grand Hyatt"));
                var savoyOoty = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Savoy"));
                var blanketMunnar = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Blanket"));
                var tamaraCoorg = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Tamara"));
                var palaisPondy = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Palais"));
                var grandMercureMys = await context.Hotels.FirstOrDefaultAsync(h => h.Name.Contains("Grand Mercure"));

                // Link Amenities to Hotels
                if (tajMumbai != null)
                {
                    tajMumbai.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = tajMumbai.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (tajGoa != null)
                {
                    tajGoa.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 9 }, // Spa
                        new HotelAmenity { HotelId = tajGoa.Id, AmenityId = 10 } // Pet Friendly
                    };
                }

                if (leelaDelhi != null)
                {
                    leelaDelhi.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 6 }, // Front desk
                        new HotelAmenity { HotelId = leelaDelhi.Id, AmenityId = 8 }  // A/C
                    };
                }

                if (jwMarriottBlr != null)
                {
                    jwMarriottBlr.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = jwMarriottBlr.Id, AmenityId = 6 }  // Front desk
                    };
                }

                if (caravelaGoa != null)
                {
                    caravelaGoa.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = caravelaGoa.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = caravelaGoa.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = caravelaGoa.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = caravelaGoa.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = caravelaGoa.Id, AmenityId = 8 }  // A/C
                    };
                }

                if (falaknumaHyd != null)
                {
                    falaknumaHyd.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = falaknumaHyd.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (rambaghJaipur != null)
                {
                    rambaghJaipur.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = rambaghJaipur.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (lakePalaceUdaipur != null)
                {
                    lakePalaceUdaipur.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = lakePalaceUdaipur.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (grandCholaChennai != null)
                {
                    grandCholaChennai.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = grandCholaChennai.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (grandHyattKochi != null)
                {
                    grandHyattKochi.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = grandHyattKochi.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (savoyOoty != null)
                {
                    savoyOoty.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 9 }, // Spa
                        new HotelAmenity { HotelId = savoyOoty.Id, AmenityId = 10 } // Pet Friendly
                    };
                }

                if (blanketMunnar != null)
                {
                    blanketMunnar.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = blanketMunnar.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (tamaraCoorg != null)
                {
                    tamaraCoorg.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = tamaraCoorg.Id, AmenityId = 9 }  // Spa
                    };
                }

                if (palaisPondy != null)
                {
                    palaisPondy.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = palaisPondy.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = palaisPondy.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = palaisPondy.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = palaisPondy.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = palaisPondy.Id, AmenityId = 7 }  // Room Service
                    };
                }

                if (grandMercureMys != null)
                {
                    grandMercureMys.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = grandMercureMys.Id, AmenityId = 7 }  // Room Service
                    };
                }

                await context.SaveChangesAsync();

                // Add Rooms
                var rooms = new List<Room>();

                if (tajMumbai != null)
                {
                    rooms.Add(new Room { HotelId = tajMumbai.Id, RoomNumber = "101", RoomType = "Standard Room", Capacity = 2, PricePerNight = 12000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = tajMumbai.Id, RoomNumber = "102", RoomType = "Deluxe King Room", Capacity = 2, PricePerNight = 18000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = tajMumbai.Id, RoomNumber = "201", RoomType = "Executive Suite", Capacity = 4, PricePerNight = 35000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (tajGoa != null)
                {
                    rooms.Add(new Room { HotelId = tajGoa.Id, RoomNumber = "201A", RoomType = "Standard Room", Capacity = 2, PricePerNight = 10000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = tajGoa.Id, RoomNumber = "202A", RoomType = "Deluxe King Room", Capacity = 4, PricePerNight = 16000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = tajGoa.Id, RoomNumber = "301", RoomType = "Executive Suite", Capacity = 6, PricePerNight = 28000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (leelaDelhi != null)
                {
                    rooms.Add(new Room { HotelId = leelaDelhi.Id, RoomNumber = "401", RoomType = "Standard Room", Capacity = 2, PricePerNight = 14000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = leelaDelhi.Id, RoomNumber = "402", RoomType = "Deluxe King Room", Capacity = 2, PricePerNight = 22000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                }

                if (jwMarriottBlr != null)
                {
                    rooms.Add(new Room { HotelId = jwMarriottBlr.Id, RoomNumber = "501", RoomType = "Standard Room", Capacity = 2, PricePerNight = 9500.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = jwMarriottBlr.Id, RoomNumber = "502", RoomType = "Deluxe King Room", Capacity = 4, PricePerNight = 15000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                }

                if (caravelaGoa != null)
                {
                    rooms.Add(new Room { HotelId = caravelaGoa.Id, RoomNumber = "101B", RoomType = "Standard Room", Capacity = 2, PricePerNight = 7500.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = caravelaGoa.Id, RoomNumber = "102B", RoomType = "Deluxe King Room", Capacity = 4, PricePerNight = 12000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                }

                if (falaknumaHyd != null)
                {
                    rooms.Add(new Room { HotelId = falaknumaHyd.Id, RoomNumber = "101F", RoomType = "Palace Room", Capacity = 2, PricePerNight = 25000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = falaknumaHyd.Id, RoomNumber = "102F", RoomType = "Historical Suite", Capacity = 2, PricePerNight = 45000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = falaknumaHyd.Id, RoomNumber = "201F", RoomType = "Royal Suite", Capacity = 4, PricePerNight = 80000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (rambaghJaipur != null)
                {
                    rooms.Add(new Room { HotelId = rambaghJaipur.Id, RoomNumber = "101R", RoomType = "Palace Room", Capacity = 2, PricePerNight = 30000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = rambaghJaipur.Id, RoomNumber = "102R", RoomType = "Historical Suite", Capacity = 2, PricePerNight = 55000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = rambaghJaipur.Id, RoomNumber = "201R", RoomType = "Grand Royal Suite", Capacity = 4, PricePerNight = 95000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (lakePalaceUdaipur != null)
                {
                    rooms.Add(new Room { HotelId = lakePalaceUdaipur.Id, RoomNumber = "101L", RoomType = "Luxury Room", Capacity = 2, PricePerNight = 32000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = lakePalaceUdaipur.Id, RoomNumber = "102L", RoomType = "Grand Royal Suite", Capacity = 4, PricePerNight = 75000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (grandCholaChennai != null)
                {
                    rooms.Add(new Room { HotelId = grandCholaChennai.Id, RoomNumber = "101C", RoomType = "Executive Club", Capacity = 2, PricePerNight = 11000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = grandCholaChennai.Id, RoomNumber = "102C", RoomType = "Towers Room", Capacity = 2, PricePerNight = 15000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = grandCholaChennai.Id, RoomNumber = "201C", RoomType = "Chola Suite", Capacity = 4, PricePerNight = 28000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (grandHyattKochi != null)
                {
                    rooms.Add(new Room { HotelId = grandHyattKochi.Id, RoomNumber = "101K", RoomType = "Standard Lake View", Capacity = 2, PricePerNight = 12000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = grandHyattKochi.Id, RoomNumber = "102K", RoomType = "Club Room", Capacity = 2, PricePerNight = 17000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = grandHyattKochi.Id, RoomNumber = "201K", RoomType = "Premium Villa", Capacity = 4, PricePerNight = 35000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (savoyOoty != null)
                {
                    rooms.Add(new Room { HotelId = savoyOoty.Id, RoomNumber = "101S", RoomType = "Standard Cottage", Capacity = 2, PricePerNight = 8500.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = savoyOoty.Id, RoomNumber = "102S", RoomType = "Premium Room", Capacity = 4, PricePerNight = 14000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                }

                if (blanketMunnar != null)
                {
                    rooms.Add(new Room { HotelId = blanketMunnar.Id, RoomNumber = "101M", RoomType = "Standard Cottage", Capacity = 2, PricePerNight = 8000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = blanketMunnar.Id, RoomNumber = "102M", RoomType = "Executive Suite", Capacity = 4, PricePerNight = 15000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (tamaraCoorg != null)
                {
                    rooms.Add(new Room { HotelId = tamaraCoorg.Id, RoomNumber = "101CO", RoomType = "Luxury Suite", Capacity = 2, PricePerNight = 18000.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = tamaraCoorg.Id, RoomNumber = "102CO", RoomType = "Eden Lotus Villa", Capacity = 4, PricePerNight = 35000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (palaisPondy != null)
                {
                    rooms.Add(new Room { HotelId = palaisPondy.Id, RoomNumber = "101P", RoomType = "French Standard Room", Capacity = 2, PricePerNight = 12000.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = palaisPondy.Id, RoomNumber = "102P", RoomType = "Palais Heritage Suite", Capacity = 4, PricePerNight = 22000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (grandMercureMys != null)
                {
                    rooms.Add(new Room { HotelId = grandMercureMys.Id, RoomNumber = "101MY", RoomType = "Deluxe King Room", Capacity = 2, PricePerNight = 7500.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = grandMercureMys.Id, RoomNumber = "102MY", RoomType = "Executive Suite", Capacity = 4, PricePerNight = 14000.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                await context.Rooms.AddRangeAsync(rooms);
                await context.SaveChangesAsync();
            }

            // 5. Seed Offers
            if (!await context.Offers.AnyAsync())
            {
                var offers = new List<Offer>
                {
                    new Offer
                    {
                        CampaignName = "Welcome Offer",
                        CouponCode = "WELCOME10",
                        DiscountPercentage = 10.00m,
                        StartDate = DateTime.UtcNow.AddDays(-10),
                        EndDate = DateTime.UtcNow.AddYears(1),
                        IsActive = true
                    },
                    new Offer
                    {
                        CampaignName = "Summer Splash Sale",
                        CouponCode = "SUMMER15",
                        DiscountPercentage = 15.00m,
                        StartDate = DateTime.UtcNow.AddDays(-5),
                        EndDate = DateTime.UtcNow.AddMonths(3),
                        IsActive = true
                    },
                    new Offer
                    {
                        CampaignName = "Super Savings Deal",
                        CouponCode = "SAVER20",
                        DiscountPercentage = 20.00m,
                        StartDate = DateTime.UtcNow.AddDays(-2),
                        EndDate = DateTime.UtcNow.AddMonths(6),
                        IsActive = true
                    }
                };
                await context.Offers.AddRangeAsync(offers);
                await context.SaveChangesAsync();
            }

            // 6. Seed Sample Bookings
            if (!await context.Bookings.AnyAsync())
            {
                var customerUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "customer");
                var roomInTajGoa = await context.Rooms.FirstOrDefaultAsync(r => r.RoomNumber == "201A");
                var roomInLeelaDelhi = await context.Rooms.FirstOrDefaultAsync(r => r.RoomNumber == "401");

                if (customerUser != null && roomInTajGoa != null && roomInLeelaDelhi != null)
                {
                    var sampleBookings = new List<Booking>
                    {
                        new Booking
                        {
                            UserId = customerUser.Id,
                            RoomId = roomInTajGoa.Id,
                            CheckInDate = DateTime.UtcNow.AddDays(5).Date,
                            CheckOutDate = DateTime.UtcNow.AddDays(8).Date,
                            NumberOfGuests = 2,
                            TotalAmount = 30000.00m,
                            BookingStatus = "Confirmed",
                            BookingDate = DateTime.UtcNow.AddDays(-5),
                            ReferenceNumber = "BK-SEED-01"
                        },
                        new Booking
                        {
                            UserId = customerUser.Id,
                            RoomId = roomInLeelaDelhi.Id,
                            CheckInDate = DateTime.UtcNow.AddDays(15).Date,
                            CheckOutDate = DateTime.UtcNow.AddDays(17).Date,
                            NumberOfGuests = 1,
                            TotalAmount = 28000.00m,
                            BookingStatus = "Confirmed",
                            BookingDate = DateTime.UtcNow.AddDays(-2),
                            ReferenceNumber = "BK-SEED-02"
                        }
                    };

                    await context.Bookings.AddRangeAsync(sampleBookings);
                    await context.SaveChangesAsync();

                    var payments = new List<Payment>
                    {
                        new Payment
                        {
                            BookingId = sampleBookings[0].Id,
                            Amount = 30000.00m,
                            PaymentDate = DateTime.UtcNow.AddDays(-5),
                            TransactionReference = "TXN-SEED-01",
                            Status = "Success"
                        },
                        new Payment
                        {
                            BookingId = sampleBookings[1].Id,
                            Amount = 28000.00m,
                            PaymentDate = DateTime.UtcNow.AddDays(-2),
                            TransactionReference = "TXN-SEED-02",
                            Status = "Success"
                        }
                    };

                    await context.Payments.AddRangeAsync(payments);

                    var histories = new List<BookingHistory>
                    {
                        new BookingHistory { BookingId = sampleBookings[0].Id, Action = "Created", ActionDate = DateTime.UtcNow.AddDays(-5), Details = "Seed booking created successfully." },
                        new BookingHistory { BookingId = sampleBookings[1].Id, Action = "Created", ActionDate = DateTime.UtcNow.AddDays(-2), Details = "Seed booking created successfully." }
                    };
                    await context.BookingHistories.AddRangeAsync(histories);

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
