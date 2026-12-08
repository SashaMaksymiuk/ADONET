interface Destination {
    id: number;
    name: string;
    distanceKm: number;
    baseFare: number;
}

interface CarriageType {
    id: number;
    typeName: string;
    surcharge: number;
}

interface Passenger {
    id: number;
    fullName: string;
    address: string;
    phone: string;
}

interface Train {
    id: number;
    trainNumber: string;
    trainType: string;
    destinationId: number;
    departureTime: string;
    arrivalTime: string;
    destination?: Destination;
}

interface Ticket {
    id: number;
    passengerId: number;
    passenger?: Passenger;
    trainId: number;
    train?: Train;
    carriageNumber: number;
    carriageTypeId: number;
    carriageType?: CarriageType;
    departureDate: string;
    urgencySurcharge: number;
    totalCost: number;
}

interface LookupsResponse {
    passengers: Passenger[];
    trains: Train[];
    carriageTypes: CarriageType[];
}

class TicketApp {
    private tickets: Ticket[] = [];

    public async init(): Promise<void> {
        await this.loadLookups();
        await this.loadTickets();
    }

    private async loadLookups(): Promise<void> {
        const res = await fetch("/api/Tickets/lookups");
        const data: LookupsResponse = await res.json();

        this.fillSelect("passengerId", data.passengers, p => `${p.fullName} (${p.phone})`);
        this.fillSelect("trainId", data.trains, t => `№${t.trainNumber} (${t.trainType}) -> ${t.destination?.name ?? ""}`);
        this.fillSelect("carriageTypeId", data.carriageTypes, c => `${c.typeName} (+${c.surcharge.toFixed(2)} грн)`);
    }

    public async loadTickets(): Promise<void> {
        const res = await fetch("/api/Tickets");
        this.tickets = await res.json();
        this.renderTable();
    }

    private fillSelect<T extends { id: number }>(selectId: string, items: T[], getText: (item: T) => string): void {
        const select = document.getElementById(selectId) as HTMLSelectElement;
        select.innerHTML = items.map(item => `<option value="${item.id}">${getText(item)}</option>`).join("");
    }

    private renderTable(): void {
        const tbody = document.getElementById("ticketsBody") as HTMLTableSectionElement;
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

    public openCreateForm(): void {
        (document.getElementById("ticketId") as HTMLInputElement).value = "0";
        (document.getElementById("formTitle") as HTMLElement).innerText = "Нове бронювання (TypeScript -> Web API)";
        (document.getElementById("carriageNumber") as HTMLInputElement).value = "1";
        (document.getElementById("departureDate") as HTMLInputElement).value = new Date().toISOString().split("T")[0];
        (document.getElementById("urgencySurcharge") as HTMLInputElement).value = "0";
        document.getElementById("formCard")?.classList.remove("d-none");
    }

    public openEditForm(id: number): void {
        const ticket = this.tickets.find(t => t.id === id);
        if (!ticket) return;

        (document.getElementById("ticketId") as HTMLInputElement).value = ticket.id.toString();
        (document.getElementById("formTitle") as HTMLElement).innerText = `Редагування квитка №${ticket.id}`;
        (document.getElementById("passengerId") as HTMLSelectElement).value = ticket.passengerId.toString();
        (document.getElementById("trainId") as HTMLSelectElement).value = ticket.trainId.toString();
        (document.getElementById("carriageNumber") as HTMLInputElement).value = ticket.carriageNumber.toString();
        (document.getElementById("carriageTypeId") as HTMLSelectElement).value = ticket.carriageTypeId.toString();
        (document.getElementById("departureDate") as HTMLInputElement).value = ticket.departureDate;
        (document.getElementById("urgencySurcharge") as HTMLInputElement).value = ticket.urgencySurcharge.toString();

        document.getElementById("formCard")?.classList.remove("d-none");
    }

    public closeForm(): void {
        document.getElementById("formCard")?.classList.add("d-none");
    }

    public async saveTicket(): Promise<void> {
        const id = parseInt((document.getElementById("ticketId") as HTMLInputElement).value, 10);
        const payload = {
            id,
            passengerId: parseInt((document.getElementById("passengerId") as HTMLSelectElement).value, 10),
            trainId: parseInt((document.getElementById("trainId") as HTMLSelectElement).value, 10),
            carriageNumber: parseInt((document.getElementById("carriageNumber") as HTMLInputElement).value, 10) || 1,
            carriageTypeId: parseInt((document.getElementById("carriageTypeId") as HTMLSelectElement).value, 10),
            departureDate: (document.getElementById("departureDate") as HTMLInputElement).value,
            urgencySurcharge: parseFloat((document.getElementById("urgencySurcharge") as HTMLInputElement).value) || 0
        };

        if (id === 0) {
            await fetch("/api/Tickets", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
        } else {
            await fetch(`/api/Tickets/${id}`, {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
        }

        this.closeForm();
        await this.loadTickets();
    }

    public async deleteTicket(id: number): Promise<void> {
        await fetch(`/api/Tickets/${id}`, { method: "DELETE" });
        await this.loadTickets();
    }
}

const app = new TicketApp();
window.addEventListener("DOMContentLoaded", () => app.init());