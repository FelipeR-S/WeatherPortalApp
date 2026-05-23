let map;
let marker;

window.initMap = (dotNetHelper) => {
    const mapElement = document.getElementById("geomap");
    if (!mapElement || map) return;
    map = L.map(mapElement).setView([-23.55, -46.63], 10);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '© OpenStreetMap contributors'
    }).addTo(map);
    map.on('click', function (e) {
        const { lat, lng } = e.latlng;
        if (marker) map.removeLayer(marker);
        marker = L.marker([lat, lng]).addTo(map);
        dotNetHelper.invokeMethodAsync("HandleMapClick", lat, lng);
    });
};

window.updateMapLocation = (lat, lng) => {
    if (map) {
        map.setView([lat, lng], 11);
        if (marker) map.removeLayer(marker);
        marker = L.marker([lat, lng]).addTo(map);
    }
};