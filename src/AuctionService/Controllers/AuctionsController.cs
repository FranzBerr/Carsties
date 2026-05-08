
using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AuctionService.Controllers
{
    [ApiController]
    [Route("api/auctions")]
    public class AuctionsController : ControllerBase
    {
        private readonly AuctionDbContext _context;
        private readonly ILogger<AuctionsController> _logger;
        private readonly IMapper _mapper;

        public AuctionsController(AuctionDbContext context, IMapper mapper, ILogger<AuctionsController> logger)

        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        // ---------------------------------------------------------
        // GET: api/auctions
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetAllAuctions()
        {
            var auctions = await _context.Auctions
            .Include(a => a.Item)
                .OrderBy(a => a.Item.Make)
                .ToListAsync();
            var auctionDtos = _mapper.Map<List<AuctionDto>>(auctions);
            return Ok(auctionDtos);
        }

        // ---------------------------------------------------------
        // GET: api/auctions/{id}
        // ---------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<AuctionDto>> GetAuctionById(Guid id)
        {
            var auction = await _context.Auctions
                .Include(a => a.Item)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
            {
                return NotFound();
            }

            var auctionDto = _mapper.Map<AuctionDto>(auction);
            return Ok(auctionDto);
        }


        // ---------------------------------------------------------
        // POST: api/auctions
        // ---------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto createAuctionDto)
        {
            var auction = _mapper.Map<Auction>(createAuctionDto);

            //TODO: add current Uswer as Seller
            auction.Seller = "test";

            //  auction.Id = Guid.NewGuid();
            _context.Auctions.Add(auction);

            var newAuction = _mapper.Map<AuctionDto>(auction);

            var result = await _context.SaveChangesAsync() > 0;
            if (!result)
            {
                _logger.LogError("Failed to create auction");
                return StatusCode(500, "Failed to create auction");
            }

            // mit [HttpGet("{id}")]
            return CreatedAtAction(nameof(GetAuctionById), new { id = auction.Id }, newAuction);
        }


        // # liefert Fehler zurück
        [HttpPut("{id:guid}")]
        public async Task<ActionResult> UpdateAuction(
            Guid id,
            [FromBody] UpdateAuctionDto updateAuctionDto,
            CancellationToken ct)
        {
            var auction = await _context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (auction == null)
            {
                return NotFound();
            }
            //TODO: check if current user is seller

            // Vollständiges Update → alle Felder müssen gesetzt sein
            // _mapper.Map(updateAuctionDto, auction);
            auction.Item.Make = updateAuctionDto.Make ?? auction.Item.Make;
            auction.Item.Model = updateAuctionDto.Model ?? auction.Item.Model;
            auction.Item.Year = updateAuctionDto.Year ?? auction.Item.Year;
            auction.Item.Color = updateAuctionDto.Color ?? auction.Item.Color;
            auction.Item.Mileage = updateAuctionDto.Mileage ?? auction.Item.Mileage;

            _mapper.Map(updateAuctionDto, auction);

            var result = await _context.SaveChangesAsync(ct) > 0;

            if (!result)
            {
                _logger.LogError("Failed to update auction {AuctionId}", id);
                return StatusCode(500, "Failed to update auction");
            }

            return Ok(_mapper.Map<AuctionDto>(auction));

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAuction(Guid id, CancellationToken ct)
        {
            var auction = await _context.Auctions
                .Include(a => a.Item)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (auction == null)
            {
                return NotFound();
            }

            //TODO: check if current user is seller

            _context.Auctions.Remove(auction);

            var result = await _context.SaveChangesAsync(ct) > 0;

            if (!result)
            {
                // return BadRequest("Failed to delete auction");
                _logger.LogError("Failed to delete auction {AuctionId}", id);
                return StatusCode(500, "Failed to delete auction");
            }

            return NoContent();
            // return Ok();
        }

    }
}