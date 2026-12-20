FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/MeetingRoomBooking.API/MeetingRoomBooking.API.csproj", "src/MeetingRoomBooking.API/"]
COPY ["src/MeetingRoomBooking.BLL/MeetingRoomBooking.BLL.csproj", "src/MeetingRoomBooking.BLL/"]
COPY ["src/MeetingRoomBooking.DAL/MeetingRoomBooking.DAL.csproj", "src/MeetingRoomBooking.DAL/"]

RUN dotnet restore "src/MeetingRoomBooking.API/MeetingRoomBooking.API.csproj"

COPY src/ src/
WORKDIR "/src/src/MeetingRoomBooking.API"
RUN dotnet publish "MeetingRoomBooking.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /app/data && chown -R $APP_UID:$APP_UID /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/meeting-room-booking.db"

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "MeetingRoomBooking.API.dll"]
