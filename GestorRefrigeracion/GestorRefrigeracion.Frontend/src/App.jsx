
import { useState } from "react";

import Sidebar from "./components/Sidebar";
import Header from "./components/Header";
import Dashboard from "./pages/Dashboard";
import Clientes from "./pages/Clientes";
import Tecnicos from "./pages/Tecnicos";
import Equipos from "./pages/Equipos";
import Servicios from "./pages/Servicios";
import Visitas from "./pages/Visitas";

import "./styles/global.css";

export default function App() {
    const [pagina, setPagina] = useState("Inicio");

    return (
        <div className="app-container">
            <Sidebar pagina={pagina} cambiarPagina={setPagina} />

            <div className="main-container">
                <Header />

                {pagina === "Inicio" && <Dashboard />}
                {pagina === "Clientes" && <Clientes />}
                {pagina === "Técnicos" && <Tecnicos />}
                {pagina === "Equipos" && <Equipos />}
                {pagina === "Servicios" && <Servicios />}
                {pagina === "Visitas" && <Visitas />}
            </div>
        </div>
    );
}
