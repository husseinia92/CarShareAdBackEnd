$(function () {
    abp.log.debug('Index.js initialized!');


    var greenIcon = L.icon({
        iconUrl: 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"%3E%3Cpath d="M135.2 117.4L109.1 192H402.9l-26.1-74.6C372.3 104.6 360.2 96 346.6 96H165.4c-13.6 0-25.7 8.6-30.2 21.4zM39.6 196.8L74.8 96.3C88.3 57.8 124.6 32 165.4 32H346.6c40.8 0 77.1 25.8 90.6 64.3l35.2 100.5c23.2 9.6 39.6 32.5 39.6 59.2V400v48c0 17.7-14.3 32-32 32H448c-17.7 0-32-14.3-32-32V400H96v48c0 17.7-14.3 32-32 32H32c-17.7 0-32-14.3-32-32V400 256c0-26.7 16.4-49.6 39.6-59.2zM128 288a32 32 0 1 0 -64 0 32 32 0 1 0 64 0zm288 32a32 32 0 1 0 0-64 32 32 0 1 0 0 64z"%3E%3C/path%3E%3C/svg%3E',
        iconSize: [20, 30]
    });

    const map = L.map('map').setView([31.972037, 35.855252], 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    }).addTo(map);

    
    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/signalr-hubs/location")
        .configureLogging(signalR.LogLevel.Information)
        .build();
    connection.on("ReceiveMessage", function (message) {
        map.eachLayer(function (layer) {
            if (layer instanceof L.Marker) {
                map.removeLayer(layer);
            }
        });

        locations.forEach(location => {
            L.marker([location.lat, location.lng], { icon: greenIcon }).addTo(map);
        });
    });

    connection.start().then(function () {
        console.log("SignalR Connected");
    }).catch(function (err) {
        return console.error(err.toString());
    });

});

$(document).ready(function () {

    var ctx = document.getElementById('daily-statistics-chart').getContext('2d');
    var dailyStatisticsChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: [],
            datasets: [{
                label:'',// statusLabel,
                data: [],
                backgroundColor: 'rgba(75, 192, 192, 0.2)',
                borderColor: 'rgba(75, 192, 192, 1)',
                borderWidth: 1
            }]
        },
        options: {
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });

    $('#advertisement-ddl, #from-date, #to-date').change(function () {
    
        fetchAndUpdateTiles();
        fetchAndUpdateChart();
        fetchAndUpdateMap();

    });

    fetchAndUpdateChart();
    fetchAndUpdateTiles();
    fetchAndUpdateMap();

    function fetchAndUpdateTiles() {


        var advertisementId = $('#advertisement-ddl').val();
        var fromDate = $('#from-date').val();
        var toDate = $('#to-date').val();

        fetch(`/Index?handler=FilteredData&advertisementId=${advertisementId}&fromDate=${fromDate}&toDate=${toDate}`)
            .then(response => response.json())
            .then(data => {
                if (data.error) {
                    console.error(data.error);
                    return;
                }

                // Update the tiles with the filtered data
                $('#total-vehicles-showing-ad').text(data.totalVehiclesShowingAd);
                $('#total-faces-displayed').text(data.totalFacesDisplayed);
                $('#leads-count').text(data.leadsCount);
                $('#total-ad-time').text(data.totalAdTime);
                $('#total-voucher-scans').text(data.totalVoucherScans);
                $('#total-voucher-downloads').text(data.totalVoucherDownloads);
            })
            .catch(error => console.error('Error fetching filtered data:', error));
    }
    function fetchAndUpdateChart(advertisementId, fromDate, toDate) {
        var advertisementId = $('#advertisement-ddl').val();
        var fromDate = $('#from-date').val();
        var toDate = $('#to-date').val();

        $.ajax({
            url: '/Index?handler=DailyStatistics', 
            data: {
                advertisementId: advertisementId,
                startDate: fromDate,
                endDate: toDate
            },
            success: function (data) {
                updateChart(data);
            }
        });
    }
    function fetchAndUpdateMap(advertisementId) {
        var advertisementId = $('#advertisement-ddl').val();
        $.ajax({
            url: '/Index?handler=VehiclesGeoLocations', // Adjust the URL as needed
            type: 'GET',
            data: { advertisementId: advertisementId },
            success: function (data) {
                debugger
                if (data != null) {
                    data.forEach(function (location) {
                        L.marker([location.lat, location.lng]).addTo(map)
                            .bindPopup('Vehicle ID: ' + location.vehicleId);
                    });
                }
            },
        });
        
    }

    function updateChart(data) {
        if (data != null) {

            var labels = data.map(item => item.dayOfWeek);
            var values = data.map(item => item.totalFacesDisplayed);

            dailyStatisticsChart.data.labels = labels;
            dailyStatisticsChart.data.datasets[0].data = values;
            dailyStatisticsChart.update();
        }
    }
    function updateMap(data) {
        debugger
        if (data != null) {

         
        }
    }
});

