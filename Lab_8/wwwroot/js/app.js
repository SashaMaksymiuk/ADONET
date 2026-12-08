"use strict";
class TicketApp {
    tickets = [];
    async init() {
        await this.loadLookups();
        await this.loadTickets();
    }
    async loadLookups() {
        const res = await fetch("/api/Tickets/lookups");
        const data = await res.json();
        this.fillSelect("passengerId", data.passengers, p => `${p.fullName} (${p.phone})`);
        this.fillSelect("trainId", data.trains, t => `№${t.trainNumber} (${t.trainType}) -> ${t.destination?.name ?? ""}`);
        this.fillSelect("carriageTypeId", data.carriageTypes, c => `${c.typeName} (+${c.surcharge.toFixed(2)} грн)`);
    }
    async loadTickets() {
        const res = await fetch("/api/Tickets");
        this.tickets = await res.json();
        this.renderTable();
    }
    fillSelect(selectId, items, getText) {
        const select = document.getElementById(selectId);
        select.innerHTML = items.map(item => `<option value="${item.id}">${getText(item)}</option>`).join("");
    }
    renderTable() {
        const tbody = document.getElementById("ticketsBody");
        tbody.innerHTML = this.tickets.map(t => `
            <tr>
                <td><strong>${t.id}</strong></td>
                <td>
                    <strong>${t.passenger?.fullName ?? ""}</strong><br>
                    <small class="text-muted">${t.passenger?.phone ?? ""}</small>
                </td>
                <td>
                    №${t.train?.trainNumber ?? ""} (${t.train?.trainType ?? ""})<br>
                    <span class="badge bg-secondary">до ${t.train?.destination?.name ?? ""}</span>
                </td>
                <td>№${t.carriageNumber} (${t.carriageType?.typeName ?? ""})</td>
                <td>
                    ${t.departureDate}<br>
                    <small>${t.train?.departureTime ?? ""} — ${t.train?.arrivalTime ?? ""}</small>
                </td>
                <td>
                    <small>База: ${(t.train?.destination?.baseFare ?? 0).toFixed(2)}</small><br>
                    <small>Вагон: +${(t.carriageType?.surcharge ?? 0).toFixed(2)} | Терм.: +${t.urgencySurcharge.toFixed(2)}</small>
                </td>
                <td><strong>${t.totalCost.toFixed(2)} грн</strong></td>
                <td class="text-center">
                    <button class="btn btn-sm btn-outline-warning me-1" onclick="app.openEditForm(${t.id})">Редагувати</button>
                    <button class="btn btn-sm btn-outline-danger" onclick="app.deleteTicket(${t.id})">Видалити</button>
                </td>
            </tr>
        `).join("");
    }
    openCreateForm() {
        document.getElementById("ticketId").value = "0";
        document.getElementById("formTitle").innerText = "Нове бронювання (TypeScript -> Web API)";
        document.getElementById("carriageNumber").value = "1";
        document.getElementById("departureDate").value = new Date().toISOString().split("T")[0];
        document.getElementById("urgencySurcharge").value = "0";
        document.getElementById("formCard")?.classList.remove("d-none");
    }
    openEditForm(id) {
        const ticket = this.tickets.find(t => t.id === id);
        if (!ticket)
            return;
        document.getElementById("ticketId").value = ticket.id.toString();
        document.getElementById("formTitle").innerText = `Редагування квитка №${ticket.id}`;
        document.getElementById("passengerId").value = ticket.passengerId.toString();
        document.getElementById("trainId").value = ticket.trainId.toString();
        document.getElementById("carriageNumber").value = ticket.carriageNumber.toString();
        document.getElementById("carriageTypeId").value = ticket.carriageTypeId.toString();
        document.getElementById("departureDate").value = ticket.departureDate;
        document.getElementById("urgencySurcharge").value = ticket.urgencySurcharge.toString();
        document.getElementById("formCard")?.classList.remove("d-none");
    }
    closeForm() {
        document.getElementById("formCard")?.classList.add("d-none");
    }
    async saveTicket() {
        const id = parseInt(document.getElementById("ticketId").value, 10);
        const payload = {
            id,
            passengerId: parseInt(document.getElementById("passengerId").value, 10),
            trainId: parseInt(document.getElementById("trainId").value, 10),
            carriageNumber: parseInt(document.getElementById("carriageNumber").value, 10) || 1,
            carriageTypeId: parseInt(document.getElementById("carriageTypeId").value, 10),
            departureDate: document.getElementById("departureDate").value,
            urgencySurcharge: parseFloat(document.getElementById("urgencySurcharge").value) || 0
        };
        if (id === 0) {
            await fetch("/api/Tickets", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
        }
        else {
            await fetch(`/api/Tickets/${id}`, {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
        }
        this.closeForm();
        await this.loadTickets();
    }
    async deleteTicket(id) {
        await fetch(`/api/Tickets/${id}`, { method: "DELETE" });
        await this.loadTickets();
    }
}
const app = new TicketApp();
window.addEventListener("DOMContentLoaded", () => app.init());
