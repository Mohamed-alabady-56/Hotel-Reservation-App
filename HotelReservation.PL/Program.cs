using HotelReservation.BLL.Services;
using HotelReservation.DAL;

namespace HotelReservation.PL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new HotelReservationContext();


            var hotelService = new HotelServices(context);
            var roomService = new RoomServices(context);
            var customerService = new CustomerServices(context);
            var reservationService = new ReservationServices(context);
            var specialService = new SpecialServices(context);

            InitialUI.Run(reservationService, customerService, roomService, hotelService,specialService);

            

        }

    }
}
