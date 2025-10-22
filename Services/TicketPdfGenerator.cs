using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkyTravel.Models;

namespace SkyTravel.Services
{
    public class TicketPdfGenerator
    {
        public byte[] Generate(Reservation res)
        {
            var passenger = res.Passenger!;
            var flight = res.Flight!;

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.Content().Column(col =>
                    {
                        col.Item().Text("SKYTRAVEL - TICKET DE VUELO").Bold().FontSize(18);
                        col.Item().Text($"Pasajero: {passenger.FullName}");
                        col.Item().Text($"Documento: {passenger.DocumentNumber}");
                        col.Item().Text($"Vuelo: {flight.Code}");
                        col.Item().Text($"Origen: {flight.Origin} - Destino: {flight.Destination}");
                        col.Item().Text($"Fecha salida: {flight.Departure:yyyy-MM-dd HH:mm}");
                        col.Item().Text($"Asiento: {res.SeatNumber}");
                        col.Item().Text($"Código de reserva: {res.ReservationCode}");
                        col.Item().Text($"Estado del ticket: Generado");
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return ms.ToArray();
        }
    }
}
