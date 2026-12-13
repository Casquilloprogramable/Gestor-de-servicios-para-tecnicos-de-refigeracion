
import { useEffect, useState } from "react";
import {
  Users,
  Wrench,
  Refrigerator,
  ClipboardList
} from "lucide-react";

import { obtenerClientes } from "../services/api";

const estadisticas = [
  { titulo: "Clientes", icono: Users },
  { titulo: "Técnicos", icono: Wrench },
  { titulo: "Equipos", icono: Refrigerator },
  { titulo: "Servicios", icono: ClipboardList }
];

export default function Dashboard() {
  const [clientes, setClientes] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    obtenerClientes()
      .then(datos => setClientes(datos))
      .catch(error => setError(error.message));
  }, []);

  return (
    <main className="dashboard">
      <div className="welcome-section">
        <h1>¡Bienvenido!</h1>
        <p>Este es el resumen general de tu sistema.</p>
      </div>

      <section className="stats-grid">
        {estadisticas.map((item) => {
          const Icono = item.icono;

          return (
            <article className="stat-card" key={item.titulo}>
              <div className="stat-icon">
                <Icono size={23} />
              </div>

              <div>
                <p>{item.titulo}</p>
                <h2>
                  {item.titulo === "Clientes"
                    ? clientes.length
                    : "0"}
                </h2>
              </div>
            </article>
          );
        })}
      </section>

      <section className="content-card">
        <h2>Conexión con el servidor</h2>

        {error ? (
          <p style={{ color: "red" }}>{error}</p>
        ) : (
          <p>Clientes obtenidos correctamente: {clientes.length}</p>
        )}
      </section>
    </main>
  );
}
