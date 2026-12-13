
import { Bell, Search } from "lucide-react";

export default function Header() {
  return (
    <header className="header">
      <div>
        <h2>Panel de administración</h2>
        <p>Gestiona las operaciones de tu negocio.</p>
      </div>

      <div className="header-actions">
        <div className="search-box">
          <Search size={18} />
          <input placeholder="Buscar..." />
        </div>

        <button className="notification-button">
          <Bell size={20} />
        </button>

        <div className="user-avatar">AD</div>
      </div>
    </header>
  );
}
