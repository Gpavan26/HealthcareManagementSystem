import * as signalR from "@microsoft/signalr";

export function createClinicalConnection() {
  const token = localStorage.getItem("token");
  return new signalR.HubConnectionBuilder()
    .withUrl(`https://localhost:7100/hubs/clinical?access_token=${token}`)
    .withAutomaticReconnect()
    .build();
}
