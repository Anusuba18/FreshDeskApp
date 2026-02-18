import { Component, OnInit } from '@angular/core';
import { FreshdeskService } from '../fresh-desk.service';

@Component({
  selector: 'app-crud-fresh-desk',
  templateUrl: './crud-fresh-desk.component.html',
  styleUrls: ['./crud-fresh-desk.component.css']
})
export class CrudFreshDeskComponent implements OnInit{
    tickets:any[]=[];
  
  ticketForm:any ={
    id:null,
    subject:'',
    description:'',
    email:'',
    priority:1,
    status:2
  };

searchText: string = '';
filteredTickets: any[] = [];
searchId: number | null = null;
searchEmail: string = '';
showCreatePopup = false;
showEditPopup = false;
isEdit=false;


  constructor(private fd:FreshdeskService){}

  ngOnInit(): void {
      this.loadTickets();
  }

loadTickets() {
  this.fd.getTickets().subscribe({
    next: (res: any[]) => {
            console.log("API RESPONSE:", res);   
      this.tickets = res;
      this.filteredTickets = [...res];
    },
    error: err => console.error(err)
  });
}

 submitTicket() {
  if (this.isEdit) {

    const updatePayload = {
      subject: this.ticketForm.subject,
      description: this.ticketForm.description,
      priority: Number(this.ticketForm.priority),
      status: Number(this.ticketForm.status)
    };

    this.fd.updateTicket(this.ticketForm.id, updatePayload).subscribe({
      next: () => {
        this.loadTickets();
        this.resetForm();
        this.showEditPopup = false;
      },
      error: err => console.error("Update Error", err)
    });

  } else {

    const createPayload = {
      subject: this.ticketForm.subject,
      description: this.ticketForm.description,
      email: this.ticketForm.email,
      priority: Number(this.ticketForm.priority),
      status: Number(this.ticketForm.status)
    };

    this.fd.createTicket(createPayload).subscribe({
      next: () => {
        this.resetForm();
        this.loadTickets();
        this.showCreatePopup = false;  
      },
      error: err => console.error("Create Error", err)
    });
  }
}



editTicket(ticket: any) {
  console.log("Editing Ticket:", ticket);

  this.ticketForm = {
    id: Number(ticket.id),
    subject: ticket.subject,
    description: ticket.description,
    email: ticket.email,
    priority: Number(ticket.priority),
    status: Number(ticket.status)
  };

  this.isEdit = true;
  this.showEditPopup = true;
}


 deleteTicket(id: number) {
  this.fd.deleteTicket(id).subscribe({
    next: () => {
      this.loadTickets();   
    },
    error: err => {
      console.error("Delete Error", err);
    }
  });
}
  searchById() {
  if (!this.searchId) return;

  this.fd.getTicketById(this.searchId).subscribe({
    next: (res:any) => {
      this.filteredTickets = [res];   
    },
    error: err => {
      console.error(err);
      alert("Ticket not found");
    }
  });
}

 
searchByEmail() {
  if (!this.searchEmail) return;

  this.fd.getTicketsByEmail(this.searchEmail).subscribe({
    next: (res:any) => {
      this.filteredTickets = res;   
    },
    error: err => {
      console.error(err);
      alert("No tickets found for this email");
    }
  });
}


  resetForm(){
    this.ticketForm={
      id:null,
      subject:'',
      description:'',
      email:'',
      priority:1,
      status:2
    };
    this.isEdit=false;
    
  }
  searchTickets() {
  if (!this.searchText || this.searchText.trim() === '') {
    this.filteredTickets = [...this.tickets];
    return;
  }

  const value = this.searchText.toLowerCase();

  this.filteredTickets = this.tickets.filter(t =>
    (t.subject && t.subject.toLowerCase().includes(value)) ||
    (t.description && t.description.toLowerCase().includes(value)) ||
    (t.email && t.email.toLowerCase().includes(value))
  );
}

filterTickets() {
  const text = this.searchText?.toLowerCase();

  if (!text) {
    this.filteredTickets = this.tickets;
    return;
  }

  this.filteredTickets = this.tickets.filter(t =>
    t.id.toString().includes(text) ||
    t.subject?.toLowerCase().includes(text) ||
    t.description?.toLowerCase().includes(text) ||
    t.email?.toLowerCase().includes(text) ||
    this.getStatusText(t.status).toLowerCase().includes(text)
  );
}


getStatusText(status: number): string {
  switch (status) {
    case 2: return 'Open';
    case 3: return 'Pending';
    case 4: return 'Resolved';
    case 5: return 'Closed';
    default: return 'Unknown';
  }
}

openCreate() {
  this.resetForm();
  this.isEdit = false;
  this.showCreatePopup = true;
}














  // tickets:any[]=[];

  // constructor(private fd:FreshdeskService) {}

  // ngOnInit(){
  //   this.loadTickets();
  // }
  // loadTickets(){
  //   this.fd.getTickets().subscribe(res=>{
  //     this.tickets=res;
  //   });
  // }

  // createTicket(){
  //   const ticket={
  //     subject:'Demo Ticket',
  //     description:'Created from Angular',
  //     email:'kaviya@gmail.com',
  //     priority:1,
  //     status:2
  //   };

  //   this.fd.createTicket(ticket).subscribe(()=>{
  //     this.loadTickets();
  //   });
  // }

  // updateTicket(id:number){
  //   this.fd.updateTicket(id,{status:3}).subscribe(()=>{
  //     this.loadTickets();
  //   });
  // }

  // deleteTicket(id:number){
  //   this.fd.deleteTicket(id).subscribe(()=>{
  //     this.loadTickets();
  //   });
  // }
}

