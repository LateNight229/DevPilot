namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    private const string RoadmapSchema = """
        CREATE TABLE dp05_node(
            id TEXT PRIMARY KEY NOT NULL, project_id TEXT NOT NULL REFERENCES project(id),
            kind TEXT NOT NULL CHECK(kind IN ('Phase','Milestone','Task')),
            parent_id TEXT, title TEXT NOT NULL CHECK(trim(title)<>''), position INTEGER NOT NULL,
            code TEXT COLLATE NOCASE, deadline TEXT,
            UNIQUE(id,project_id), UNIQUE(project_id,code),
            FOREIGN KEY(parent_id,project_id) REFERENCES dp05_node(id,project_id),
            CHECK(kind <> 'Phase' OR parent_id IS NULL),
            CHECK(kind <> 'Task' OR (code IS NOT NULL AND trim(code)<>'')),
            CHECK(kind = 'Task' OR (code IS NULL AND deadline IS NULL)));
        CREATE INDEX ix_dp05_tree ON dp05_node(project_id,parent_id,position);
        INSERT INTO dp05_node
            SELECT id,project_id,'Phase',NULL,title,sort_order,NULL,NULL FROM dp03_phase;
        INSERT INTO dp05_node
            SELECT id,project_id,'Milestone',phase_id,title,0,NULL,NULL FROM dp03_milestone;
        INSERT INTO dp05_node
            SELECT t.id,t.project_id,'Task',m.milestone_id,t.title,0,t.code,NULL
            FROM dp03_task m JOIN task t ON t.id=m.id WHERE m.reason<>'Container';
        CREATE TABLE dp05_dependency(
            project_id TEXT NOT NULL, task_id TEXT NOT NULL, prerequisite_id TEXT NOT NULL,
            PRIMARY KEY(task_id,prerequisite_id), CHECK(task_id<>prerequisite_id),
            FOREIGN KEY(task_id,project_id) REFERENCES dp05_node(id,project_id),
            FOREIGN KEY(prerequisite_id,project_id) REFERENCES dp05_node(id,project_id));
        INSERT INTO dp05_dependency
            SELECT t.project_id,t.id,p.id FROM dependency d
            JOIN dp05_node t ON t.id=d.dependent_node_id AND t.kind='Task'
            JOIN dp05_node p ON p.id=d.prerequisite_node_id AND p.kind='Task' AND p.project_id=t.project_id
            WHERE d.retired_at IS NULL;
        CREATE TABLE dp05_profile(
            project_id TEXT PRIMARY KEY REFERENCES project(id), scope TEXT,
            priority INTEGER NOT NULL CHECK(priority BETWEEN 1 AND 5), repo_path TEXT, deadline TEXT,
            next_task_id TEXT, FOREIGN KEY(next_task_id,project_id) REFERENCES dp05_node(id,project_id));
        INSERT INTO dp05_profile SELECT project_id,scope,priority,repo_path,deadline,next_task_id FROM dp04_project;
        DROP TABLE dp04_project;
        ALTER TABLE dp05_profile RENAME TO dp04_project;
        """;
}
