using System;
using AuctionService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Data;

public class AuctionDbContext(DbContextOptions options) : DbContext(options)
{

    //ya se encuentra item adentro de auction
    public DbSet<Auction> Auctions { get; set; }

    
}
