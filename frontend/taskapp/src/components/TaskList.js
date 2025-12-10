import { useState, useMemo } from "react";
import TaskItem from "./TaskItem";
import "./TaskList.css";

function normalizePriority(p) {
  if (p === 0 || p === "0") return "low";
  if (p === 1 || p === "1") return "medium";
  if (p === 2 || p === "2") return "high";
  if (typeof p === "string") return p.toLowerCase();
  return "medium";
}

export default function TaskList({ tasks = [], onDelete, onUpdate, onArchive }) {
  const [query, setQuery] = useState("");
  const [priorityFilter, setPriorityFilter] = useState("All");
  const [showArchived, setShowArchived] = useState(false);
  const [sortBy, setSortBy] = useState("created_desc");

  const filtered = useMemo(() => {
    let list = tasks.slice();

    if (!showArchived) {
      list = list.filter(t => !t.isArchived);
    }

    if (query.trim()) {
      const q = query.toLowerCase();
      list = list.filter(t =>
        (t.title + " " + (t.description || "")).toLowerCase().includes(q) ||
        (t.tags || []).some(tag => tag.toLowerCase().includes(q))
      );
    }

    // FILTRO PRIORIDAD — AHORA CORRECTO
    if (priorityFilter !== "All") {
      const pf = priorityFilter.toLowerCase();

      list = list.filter(t => {
        const prio = normalizePriority(t.priorityLevel);
        return prio === pf;
      });
    }

    // ORDEN
    if (sortBy === "deadline_asc") {
      list.sort((a,b) => {
        if (!a.deadline) return 1;
        if (!b.deadline) return -1;
        return new Date(a.deadline) - new Date(b.deadline);
      });
    } else if (sortBy === "priority_desc") {
      const order = { high: 2, medium: 1, low: 0 };
      list.sort((a,b) =>
        order[normalizePriority(b.priorityLevel)] -
        order[normalizePriority(a.priorityLevel)]
      );
    } else {
      list.sort((a,b) => new Date(b.createdAt) - new Date(a.createdAt));
    }

    return list;
  }, [tasks, query, priorityFilter, showArchived, sortBy]);

  return (
    <div>
      <div className="tasklist-toolbar" style={{ display: "flex", gap: 8, marginBottom: 12 }}>
        <input placeholder="Buscar..." value={query} onChange={e => setQuery(e.target.value)} />

        <select value={priorityFilter} onChange={e => setPriorityFilter(e.target.value)}>
          <option>All</option>
          <option>High</option>
          <option>Medium</option>
          <option>Low</option>
        </select>

        <select value={sortBy} onChange={e => setSortBy(e.target.value)}>
          <option value="created_desc">Recientes</option>
          <option value="deadline_asc">Próximo deadline</option>
          <option value="priority_desc">Prioridad</option>
        </select>

        <label style={{ marginLeft: "auto", display: "flex", alignItems: "center", gap: 6 }}>
          <input type="checkbox" checked={showArchived} onChange={e => setShowArchived(e.target.checked)} />
          Mostrar archivadas
        </label>
      </div>

      <div className="task-list">
        {filtered.map(task => (
          <TaskItem
            key={task.id}
            task={{
              ...task,
              priorityLevel: normalizePriority(task.priorityLevel)
            }}
            onDelete={onDelete}
            onUpdate={onUpdate}
            onArchive={onArchive}
          />
        ))}
      </div>
    </div>
  );
}
