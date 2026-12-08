-- Reference only; NOT a production EF Core migration.
PRAGMA foreign_keys=ON;
BEGIN;
CREATE TABLE workspace (
  id TEXT NOT NULL PRIMARY KEY,
  name TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0,
  CHECK(revision>=0)
);
CREATE TABLE device (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  label TEXT NOT NULL,
  registered_at INTEGER NOT NULL,
  revoked_at INTEGER,
  last_seen_at INTEGER
);
CREATE TABLE rule_set (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  version INTEGER NOT NULL,
  config TEXT NOT NULL CHECK(json_valid(config)),
  schema_version INTEGER NOT NULL,
  approved_at INTEGER NOT NULL,
  reason TEXT NOT NULL,
  UNIQUE(workspace_id,version),
  CHECK(version>0 AND schema_version>0)
);
CREATE TABLE workspace_settings (
  workspace_id TEXT NOT NULL PRIMARY KEY REFERENCES workspace(id),
  active_rule_id TEXT NOT NULL REFERENCES rule_set(id),
  timezone TEXT NOT NULL,
  settings TEXT NOT NULL CHECK(json_valid(settings)),
  revision INTEGER NOT NULL DEFAULT 0,
  updated_at INTEGER NOT NULL
);
CREATE TABLE device_settings (
  device_id TEXT NOT NULL PRIMARY KEY REFERENCES device(id),
  settings TEXT NOT NULL CHECK(json_valid(settings)),
  updated_at INTEGER NOT NULL
);
CREATE TABLE project (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  code TEXT NOT NULL,
  name TEXT NOT NULL,
  description TEXT,
  lifecycle TEXT NOT NULL,
  previous_lifecycle TEXT,
  value_rating INTEGER,
  activated_at INTEGER,
  resumed_at INTEGER,
  next_review_date TEXT,
  pause_reason TEXT,
  created_at INTEGER NOT NULL,
  updated_at INTEGER NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0,
  UNIQUE(workspace_id,code),
  CHECK(lifecycle IN ('Draft','Active','Paused','Completed','Archived')),
  CHECK(value_rating BETWEEN 1 AND 5),
  CHECK(lifecycle <> 'Paused' OR (pause_reason IS NOT NULL AND next_review_date IS NOT NULL))
);
CREATE TABLE goal (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  title TEXT NOT NULL,
  description TEXT,
  required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
  retired_at INTEGER,
  revision INTEGER NOT NULL DEFAULT 0,
  UNIQUE(id,project_id)
);
CREATE TABLE work_node (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  kind TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  retired_at INTEGER,
  UNIQUE(id,project_id),
  CHECK(kind IN ('Milestone','Task','Action'))
);
CREATE TABLE milestone (
  id TEXT NOT NULL PRIMARY KEY REFERENCES work_node(id),
  project_id TEXT NOT NULL REFERENCES project(id),
  goal_id TEXT,
  code TEXT NOT NULL,
  title TEXT NOT NULL,
  deliverable TEXT,
  revision INTEGER NOT NULL DEFAULT 0,
  UNIQUE(id,project_id),
  UNIQUE(project_id,code),
  FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
  FOREIGN KEY(goal_id,project_id) REFERENCES goal(id,project_id)
);
CREATE TABLE phase (
  id TEXT NOT NULL PRIMARY KEY,
  milestone_id TEXT NOT NULL REFERENCES milestone(id),
  name TEXT NOT NULL,
  sort_order INTEGER NOT NULL DEFAULT 0,
  retired_at INTEGER,
  UNIQUE(id,milestone_id)
);
CREATE TABLE task (
  id TEXT NOT NULL PRIMARY KEY REFERENCES work_node(id),
  project_id TEXT NOT NULL REFERENCES project(id),
  milestone_id TEXT,
  phase_id TEXT,
  parent_task_id TEXT,
  code TEXT NOT NULL,
  title TEXT NOT NULL,
  is_container INTEGER NOT NULL DEFAULT 0 CHECK(is_container IN (0,1)),
  status TEXT NOT NULL,
  goal TEXT,
  scope TEXT,
  input_spec TEXT,
  output_spec TEXT,
  next_action TEXT,
  estimate_minutes INTEGER CHECK(estimate_minutes>=0),
  remaining_minutes INTEGER CHECK(remaining_minutes>=0),
  dependency_reviewed INTEGER NOT NULL DEFAULT 0 CHECK(dependency_reviewed IN (0,1)),
  readiness_confirmed_revision INTEGER,
  acceptance_review_required INTEGER NOT NULL DEFAULT 0 CHECK(acceptance_review_required IN (0,1)),
  created_at INTEGER NOT NULL,
  updated_at INTEGER NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0,
  UNIQUE(id,project_id),
  UNIQUE(id,milestone_id),
  UNIQUE(project_id,code),
  FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
  FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id),
  FOREIGN KEY(phase_id,milestone_id) REFERENCES phase(id,milestone_id),
  FOREIGN KEY(parent_task_id,project_id) REFERENCES task(id,project_id),
  CHECK(phase_id IS NULL OR milestone_id IS NOT NULL),
  CHECK(parent_task_id IS NULL OR parent_task_id<>id),
  CHECK(status IN ('Backlog','Ready','InProgress','Blocked','InReview','Done','Cancelled')),
  CHECK(status<>'Done' OR (remaining_minutes IS NOT NULL AND remaining_minutes=0))
);
CREATE TABLE dependency (
  id TEXT NOT NULL PRIMARY KEY,
  prerequisite_node_id TEXT NOT NULL REFERENCES work_node(id),
  dependent_node_id TEXT NOT NULL REFERENCES work_node(id),
  created_at INTEGER NOT NULL,
  retired_at INTEGER,
  reason TEXT,
  CHECK(prerequisite_node_id<>dependent_node_id)
);
CREATE TABLE criterion (
  id TEXT NOT NULL PRIMARY KEY,
  node_id TEXT NOT NULL REFERENCES work_node(id),
  code TEXT NOT NULL,
  retired_at INTEGER,
  UNIQUE(node_id,code),
  UNIQUE(id,node_id)
);
CREATE TABLE criterion_revision (
  id TEXT NOT NULL PRIMARY KEY,
  criterion_id TEXT NOT NULL REFERENCES criterion(id),
  version INTEGER NOT NULL,
  statement TEXT NOT NULL,
  mandatory INTEGER NOT NULL DEFAULT 1 CHECK(mandatory IN (0,1)),
  created_at INTEGER NOT NULL,
  reason TEXT NOT NULL,
  UNIQUE(criterion_id,version),
  CHECK(version>0),
  UNIQUE(id,criterion_id)
);
CREATE TABLE acceptance (
  id TEXT NOT NULL PRIMARY KEY,
  node_id TEXT NOT NULL REFERENCES work_node(id),
  node_revision INTEGER NOT NULL,
  plan_revision_id TEXT REFERENCES plan_revision(id),
  accepted_at INTEGER NOT NULL,
  actor TEXT NOT NULL,
  reason TEXT NOT NULL,
  command_id TEXT NOT NULL,
  UNIQUE(command_id,node_id),
  UNIQUE(id,node_id)
);
CREATE TABLE acceptance_result (
  id TEXT NOT NULL PRIMARY KEY,
  acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
  criterion_revision_id TEXT NOT NULL REFERENCES criterion_revision(id),
  result TEXT NOT NULL,
  attestation TEXT,
  evidence_refs TEXT NOT NULL CHECK(json_valid(evidence_refs)),
  recorded_at INTEGER NOT NULL,
  UNIQUE(acceptance_id,criterion_revision_id),
  CHECK(result IN ('Pass','Fail','Attested','NotApplicable')),
  CHECK(result<>'Attested' OR attestation IS NOT NULL)
);
CREATE TABLE acceptance_invalidation (
  id TEXT NOT NULL PRIMARY KEY,
  acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
  reason TEXT NOT NULL,
  invalidated_at INTEGER NOT NULL,
  actor TEXT NOT NULL,
  command_id TEXT NOT NULL,
  UNIQUE(acceptance_id,command_id)
);
CREATE TABLE blocker (
  id TEXT NOT NULL PRIMARY KEY,
  node_id TEXT NOT NULL REFERENCES work_node(id),
  kind TEXT NOT NULL,
  summary TEXT NOT NULL,
  severity TEXT NOT NULL,
  next_action TEXT,
  next_review_date TEXT,
  opened_at INTEGER NOT NULL,
  resolved_at INTEGER,
  resolution TEXT,
  revision INTEGER NOT NULL DEFAULT 0,
  CHECK(resolved_at IS NULL OR resolution IS NOT NULL)
);
CREATE TABLE action_item (
  id TEXT NOT NULL PRIMARY KEY REFERENCES work_node(id),
  project_id TEXT NOT NULL REFERENCES project(id),
  target_node_id TEXT REFERENCES work_node(id),
  kind TEXT NOT NULL,
  issue_key TEXT NOT NULL,
  title TEXT NOT NULL,
  estimate_minutes INTEGER NOT NULL CHECK(estimate_minutes>=0),
  status TEXT NOT NULL,
  outcome TEXT,
  next_review_date TEXT,
  created_at INTEGER NOT NULL,
  closed_at INTEGER,
  revision INTEGER NOT NULL DEFAULT 0,
  FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
  CHECK(estimate_minutes>0),
  CHECK(status IN ('Open','InProgress','Done','Cancelled'))
);
CREATE TABLE readiness_check (
  task_id TEXT NOT NULL REFERENCES task(id),
  task_revision INTEGER NOT NULL,
  check_key TEXT NOT NULL,
  passed INTEGER NOT NULL CHECK(passed IN (0,1)),
  reason TEXT,
  confirmed_at INTEGER,
  PRIMARY KEY(task_id,task_revision,check_key),
  CHECK(check_key IN ('Goal','Scope','InputOutput','Dependency','Acceptance','NextAction','Estimate'))
);
CREATE TABLE plan_revision (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  version INTEGER NOT NULL,
  parent_id TEXT,
  kind TEXT NOT NULL,
  status TEXT NOT NULL,
  reason TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  approved_at INTEGER,
  approved_by TEXT,
  UNIQUE(project_id,version),
  UNIQUE(id,project_id),
  FOREIGN KEY(parent_id,project_id) REFERENCES plan_revision(id,project_id),
  CHECK(version>0),
  CHECK(kind IN ('Baseline','Current')),
  CHECK(status IN ('Draft','Approved','Rejected')),
  CHECK(status<>'Approved' OR (approved_at IS NOT NULL AND approved_by IS NOT NULL))
);
CREATE TABLE plan_head (
  project_id TEXT NOT NULL PRIMARY KEY REFERENCES project(id),
  original_baseline_id TEXT,
  selected_baseline_id TEXT,
  current_plan_id TEXT,
  revision INTEGER NOT NULL DEFAULT 0,
  FOREIGN KEY(original_baseline_id,project_id) REFERENCES plan_revision(id,project_id),
  FOREIGN KEY(selected_baseline_id,project_id) REFERENCES plan_revision(id,project_id),
  FOREIGN KEY(current_plan_id,project_id) REFERENCES plan_revision(id,project_id)
);
CREATE TABLE plan_milestone (
  id TEXT NOT NULL PRIMARY KEY,
  plan_revision_id TEXT NOT NULL,
  project_id TEXT NOT NULL,
  milestone_id TEXT NOT NULL,
  start_date TEXT,
  due_date TEXT,
  due_exclusive INTEGER,
  timezone TEXT NOT NULL,
  weight_mode TEXT NOT NULL,
  rollup_weight INTEGER,
  required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
  acceptance_spec TEXT NOT NULL CHECK(json_valid(acceptance_spec)),
  FOREIGN KEY(plan_revision_id,project_id) REFERENCES plan_revision(id,project_id),
  FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id),
  UNIQUE(plan_revision_id,milestone_id),
  UNIQUE(id,project_id),
  CHECK(weight_mode IN ('EffortMinutes','Points')),
  CHECK(rollup_weight IS NULL OR rollup_weight>0),
  CHECK(start_date IS NULL OR due_date IS NULL OR start_date<=due_date),
  CHECK((due_date IS NULL)=(due_exclusive IS NULL))
);
CREATE TABLE plan_leaf (
  id TEXT NOT NULL PRIMARY KEY,
  plan_milestone_id TEXT NOT NULL,
  project_id TEXT NOT NULL,
  task_id TEXT NOT NULL,
  weight INTEGER,
  planned_completion_date TEXT,
  planned_completion_exclusive INTEGER,
  required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
  deliverable_spec TEXT NOT NULL CHECK(json_valid(deliverable_spec)),
  FOREIGN KEY(plan_milestone_id,project_id) REFERENCES plan_milestone(id,project_id),
  FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
  UNIQUE(plan_milestone_id,task_id),
  CHECK(weight IS NULL OR weight>0),
  CHECK((planned_completion_date IS NULL)=(planned_completion_exclusive IS NULL))
);
CREATE TABLE baseline_mapping (
  id TEXT NOT NULL PRIMARY KEY,
  original_leaf_id TEXT NOT NULL REFERENCES plan_leaf(id),
  current_plan_id TEXT NOT NULL REFERENCES plan_revision(id),
  version INTEGER NOT NULL,
  mode TEXT NOT NULL,
  reason TEXT NOT NULL,
  approved_at INTEGER NOT NULL,
  approved_by TEXT NOT NULL,
  UNIQUE(original_leaf_id,current_plan_id,version),
  CHECK(mode IN ('ReplacementAll','Removed','Unchanged','Unknown'))
);
CREATE TABLE baseline_mapping_member (
  mapping_id TEXT NOT NULL REFERENCES baseline_mapping(id),
  replacement_leaf_id TEXT NOT NULL REFERENCES plan_leaf(id),
  PRIMARY KEY(mapping_id,replacement_leaf_id)
);
CREATE TABLE calendar_rule (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  weekday INTEGER NOT NULL,
  start_minute INTEGER NOT NULL,
  end_minute INTEGER NOT NULL,
  effective_from TEXT NOT NULL,
  effective_to TEXT,
  timezone TEXT NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0,
  CHECK(weekday BETWEEN 1 AND 7),
  CHECK(start_minute>=0 AND end_minute<=1440 AND start_minute<end_minute),
  CHECK(effective_to IS NULL OR effective_to>=effective_from)
);
CREATE TABLE calendar_exception (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  local_date TEXT NOT NULL,
  timezone TEXT NOT NULL,
  kind TEXT NOT NULL,
  start_at INTEGER,
  end_at INTEGER,
  reason TEXT NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0,
  CHECK(kind IN ('DayOff','Available','Commitment')),
  CHECK((start_at IS NULL AND end_at IS NULL AND kind='DayOff') OR (start_at IS NOT NULL AND end_at IS NOT NULL AND end_at>start_at))
);
CREATE TABLE allocation_revision (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  week_start TEXT NOT NULL,
  timezone TEXT NOT NULL,
  version INTEGER NOT NULL,
  status TEXT NOT NULL,
  reserve_minutes INTEGER NOT NULL CHECK(reserve_minutes>=0),
  capacity_snapshot TEXT NOT NULL CHECK(json_valid(capacity_snapshot)),
  approved_at INTEGER,
  reason TEXT NOT NULL,
  UNIQUE(workspace_id,week_start,version),
  CHECK(status IN ('Draft','Approved','Superseded')),
  CHECK(status<>'Approved' OR approved_at IS NOT NULL)
);
CREATE TABLE allocation_item (
  id TEXT NOT NULL PRIMARY KEY,
  allocation_revision_id TEXT NOT NULL REFERENCES allocation_revision(id),
  project_id TEXT NOT NULL REFERENCES project(id),
  local_date TEXT,
  minutes INTEGER NOT NULL CHECK(minutes>=0)
);
CREATE TABLE priority_override (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  kind TEXT NOT NULL,
  payload TEXT NOT NULL CHECK(json_valid(payload)),
  reason TEXT NOT NULL,
  valid_from INTEGER NOT NULL,
  valid_until INTEGER,
  revoked_at INTEGER,
  created_at INTEGER NOT NULL,
  CHECK(valid_until IS NULL OR valid_until>valid_from)
);
CREATE TABLE daily_plan (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  local_date TEXT NOT NULL,
  timezone TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  UNIQUE(workspace_id,local_date)
);
CREATE TABLE daily_plan_revision (
  id TEXT NOT NULL PRIMARY KEY,
  daily_plan_id TEXT NOT NULL REFERENCES daily_plan(id),
  version INTEGER NOT NULL,
  base_revision_id TEXT REFERENCES daily_plan_revision(id),
  status TEXT NOT NULL,
  available_minutes INTEGER NOT NULL CHECK(available_minutes>=0),
  commitment_minutes INTEGER NOT NULL CHECK(commitment_minutes>=0),
  buffer_minutes INTEGER NOT NULL CHECK(buffer_minutes>=0),
  net_minutes INTEGER NOT NULL CHECK(net_minutes>=0),
  input_revision INTEGER NOT NULL,
  rule_set_id TEXT NOT NULL REFERENCES rule_set(id),
  created_at INTEGER NOT NULL,
  approved_at INTEGER,
  reason TEXT,
  UNIQUE(daily_plan_id,version),
  CHECK(status IN ('Draft','Approved','Closed','Superseded')),
  CHECK(net_minutes=max(0,available_minutes-commitment_minutes-buffer_minutes)),
  CHECK(status NOT IN ('Approved','Closed') OR approved_at IS NOT NULL)
);
CREATE TABLE daily_plan_item (
  id TEXT NOT NULL PRIMARY KEY,
  daily_plan_id TEXT NOT NULL REFERENCES daily_plan(id),
  node_id TEXT NOT NULL REFERENCES work_node(id),
  carry_from_item_id TEXT REFERENCES daily_plan_item(id),
  created_at INTEGER NOT NULL,
  UNIQUE(id,daily_plan_id)
);
CREATE TABLE daily_plan_slot (
  id TEXT NOT NULL PRIMARY KEY,
  plan_revision_id TEXT NOT NULL REFERENCES daily_plan_revision(id),
  item_id TEXT NOT NULL REFERENCES daily_plan_item(id),
  start_at INTEGER,
  end_at INTEGER,
  duration_minutes INTEGER NOT NULL CHECK(duration_minutes>=0),
  sort_order INTEGER NOT NULL,
  pinned INTEGER NOT NULL DEFAULT 0 CHECK(pinned IN (0,1)),
  schedule_state TEXT NOT NULL,
  reason_codes TEXT NOT NULL CHECK(json_valid(reason_codes)),
  UNIQUE(plan_revision_id,item_id),
  CHECK(duration_minutes>0),
  CHECK(schedule_state IN ('Scheduled','Unscheduled','Cancelled')),
  CHECK((schedule_state='Scheduled' AND start_at IS NOT NULL AND end_at IS NOT NULL AND end_at>start_at) OR (schedule_state<>'Scheduled' AND start_at IS NULL AND end_at IS NULL))
);
CREATE TABLE plan_item_outcome (
  id TEXT NOT NULL PRIMARY KEY,
  item_id TEXT NOT NULL REFERENCES daily_plan_item(id),
  status TEXT NOT NULL,
  summary TEXT,
  recorded_at INTEGER NOT NULL,
  actor TEXT NOT NULL,
  command_id TEXT NOT NULL,
  UNIQUE(item_id,command_id),
  CHECK(status IN ('Pending','InProgress','Completed','Partial','Skipped','Cancelled'))
);
CREATE TABLE work_session (
  id TEXT NOT NULL PRIMARY KEY,
  device_id TEXT NOT NULL REFERENCES device(id),
  node_id TEXT NOT NULL REFERENCES work_node(id),
  plan_item_id TEXT REFERENCES daily_plan_item(id),
  predecessor_id TEXT REFERENCES work_session(id),
  status TEXT NOT NULL,
  work_kind TEXT NOT NULL,
  timezone TEXT NOT NULL,
  started_at INTEGER NOT NULL,
  ended_at INTEGER,
  last_heartbeat_at INTEGER,
  revision INTEGER NOT NULL DEFAULT 0,
  CHECK(status IN ('Running','Paused','Interrupted','Stopped')),
  CHECK(work_kind IN ('Execution','Administration')),
  CHECK(ended_at IS NULL OR ended_at>=started_at),
  CHECK(status<>'Stopped' OR ended_at IS NOT NULL)
);
CREATE TABLE session_segment (
  id TEXT NOT NULL PRIMARY KEY,
  session_id TEXT NOT NULL REFERENCES work_session(id),
  kind TEXT NOT NULL,
  start_at INTEGER NOT NULL,
  end_at INTEGER,
  elapsed_seconds INTEGER,
  confirmed INTEGER NOT NULL DEFAULT 0 CHECK(confirmed IN (0,1)),
  heartbeat_at INTEGER,
  reason TEXT,
  CHECK(kind IN ('Active','Pause')),
  CHECK(end_at IS NULL OR end_at>=start_at),
  CHECK(elapsed_seconds IS NULL OR elapsed_seconds>=0),
  CHECK(confirmed=0 OR (end_at IS NOT NULL AND elapsed_seconds IS NOT NULL))
);
CREATE TABLE session_adjustment (
  id TEXT NOT NULL PRIMARY KEY,
  segment_id TEXT NOT NULL REFERENCES session_segment(id),
  version INTEGER NOT NULL,
  corrected_start_at INTEGER NOT NULL,
  corrected_end_at INTEGER NOT NULL,
  confirmed_seconds INTEGER NOT NULL,
  reason TEXT NOT NULL,
  actor TEXT NOT NULL,
  recorded_at INTEGER NOT NULL,
  UNIQUE(segment_id,version),
  CHECK(corrected_end_at>=corrected_start_at AND confirmed_seconds>=0)
);
CREATE TABLE session_overlap (
  id TEXT NOT NULL PRIMARY KEY,
  session_a_id TEXT NOT NULL REFERENCES work_session(id),
  session_b_id TEXT NOT NULL REFERENCES work_session(id),
  start_at INTEGER NOT NULL,
  end_at INTEGER NOT NULL,
  resolution TEXT CHECK(json_valid(resolution)),
  resolved_at INTEGER,
  CHECK(session_a_id<session_b_id AND end_at>start_at),
  UNIQUE(session_a_id,session_b_id,start_at,end_at)
);
CREATE TABLE checkpoint (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  session_id TEXT REFERENCES work_session(id),
  created_at INTEGER NOT NULL
);
CREATE TABLE checkpoint_revision (
  id TEXT NOT NULL PRIMARY KEY,
  checkpoint_id TEXT NOT NULL REFERENCES checkpoint(id),
  version INTEGER NOT NULL,
  status TEXT NOT NULL,
  summary TEXT,
  completed TEXT NOT NULL CHECK(json_valid(completed)),
  remaining TEXT NOT NULL CHECK(json_valid(remaining)),
  blockers TEXT NOT NULL CHECK(json_valid(blockers)),
  decisions TEXT NOT NULL CHECK(json_valid(decisions)),
  next_action TEXT,
  remaining_minutes INTEGER CHECK(remaining_minutes>=0),
  context_refs TEXT NOT NULL CHECK(json_valid(context_refs)),
  source TEXT NOT NULL,
  base_node_revision INTEGER,
  base_plan_revision_id TEXT REFERENCES plan_revision(id),
  created_at INTEGER NOT NULL,
  confirmed_at INTEGER,
  confirmed_by TEXT,
  UNIQUE(checkpoint_id,version),
  CHECK(status IN ('Draft','Pending','Confirmed')),
  CHECK(status<>'Confirmed' OR (confirmed_at IS NOT NULL AND confirmed_by IS NOT NULL AND summary IS NOT NULL AND next_action IS NOT NULL))
);
CREATE TABLE review_record (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  project_id TEXT REFERENCES project(id),
  kind TEXT NOT NULL,
  period_start TEXT NOT NULL,
  period_end TEXT NOT NULL,
  timezone TEXT NOT NULL,
  version INTEGER NOT NULL,
  status TEXT NOT NULL,
  summary TEXT NOT NULL CHECK(json_valid(summary)),
  decisions TEXT NOT NULL CHECK(json_valid(decisions)),
  approved_at INTEGER,
  created_at INTEGER NOT NULL,
  CHECK(kind IN ('Daily','Weekly','Project')),
  CHECK(period_end>=period_start),
  CHECK(status IN ('Draft','Approved')),
  CHECK(status<>'Approved' OR approved_at IS NOT NULL)
);
CREATE TABLE meaningful_activity (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  kind TEXT NOT NULL,
  source_key TEXT NOT NULL,
  occurred_at INTEGER NOT NULL,
  recorded_at INTEGER NOT NULL,
  source_refs TEXT NOT NULL CHECK(json_valid(source_refs)),
  invalidated_at INTEGER,
  UNIQUE(project_id,kind,source_key)
);
CREATE TABLE evaluation_run (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  rule_set_id TEXT NOT NULL REFERENCES rule_set(id),
  as_of INTEGER NOT NULL,
  input_revision INTEGER NOT NULL,
  timezone TEXT NOT NULL,
  trigger_key TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  UNIQUE(workspace_id,trigger_key,rule_set_id,input_revision)
);
CREATE TABLE progress_snapshot (
  id TEXT NOT NULL PRIMARY KEY,
  run_id TEXT NOT NULL REFERENCES evaluation_run(id),
  project_id TEXT NOT NULL REFERENCES project(id),
  milestone_id TEXT REFERENCES milestone(id),
  plan_revision_id TEXT NOT NULL REFERENCES plan_revision(id),
  scope_kind TEXT NOT NULL,
  earned_weight INTEGER,
  total_weight INTEGER,
  actual_ppm INTEGER,
  expected_ppm INTEGER,
  coverage_ppm INTEGER,
  acceptance_state TEXT NOT NULL,
  reasons TEXT NOT NULL CHECK(json_valid(reasons)),
  source_refs TEXT NOT NULL CHECK(json_valid(source_refs)),
  CHECK(scope_kind IN ('Original','SelectedBaseline','Current')),
  CHECK(actual_ppm BETWEEN 0 AND 1000000),
  CHECK(expected_ppm BETWEEN 0 AND 1000000),
  CHECK(coverage_ppm BETWEEN 0 AND 1000000),
  CHECK(total_weight IS NULL OR total_weight>0),
  CHECK(earned_weight IS NULL OR (earned_weight>=0 AND (total_weight IS NULL OR earned_weight<=total_weight)))
);
CREATE TABLE engine_result (
  id TEXT NOT NULL PRIMARY KEY,
  run_id TEXT NOT NULL REFERENCES evaluation_run(id),
  project_id TEXT REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  kind TEXT NOT NULL,
  result_key TEXT NOT NULL,
  availability TEXT NOT NULL,
  coverage_ppm INTEGER,
  confidence TEXT,
  payload TEXT NOT NULL CHECK(json_valid(payload)),
  payload_version INTEGER NOT NULL,
  reasons TEXT NOT NULL CHECK(json_valid(reasons)),
  source_refs TEXT NOT NULL CHECK(json_valid(source_refs)),
  assumptions TEXT NOT NULL CHECK(json_valid(assumptions)),
  UNIQUE(run_id,kind,result_key),
  CHECK(availability IN ('Known','Unknown','NotApplicable','NotEligible','Conflict')),
  CHECK(coverage_ppm BETWEEN 0 AND 1000000)
);
CREATE TABLE recovery_scenario (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  run_id TEXT NOT NULL REFERENCES evaluation_run(id),
  base_plan_revision_id TEXT REFERENCES plan_revision(id),
  status TEXT NOT NULL,
  proposal TEXT NOT NULL CHECK(json_valid(proposal)),
  comparison TEXT NOT NULL CHECK(json_valid(comparison)),
  created_at INTEGER NOT NULL,
  decided_at INTEGER,
  reason TEXT,
  CHECK(status IN ('Draft','Approved','Rejected','Stale','Applied'))
);
CREATE TABLE repository (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  label TEXT NOT NULL,
  remote_fingerprint TEXT,
  status TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  revision INTEGER NOT NULL DEFAULT 0
);
CREATE TABLE repository_binding (
  repository_id TEXT NOT NULL REFERENCES repository(id),
  device_id TEXT NOT NULL REFERENCES device(id),
  root_path TEXT NOT NULL,
  status TEXT NOT NULL,
  last_scan_at INTEGER,
  last_success_at INTEGER,
  last_error_code TEXT,
  PRIMARY KEY(repository_id,device_id),
  UNIQUE(device_id,root_path)
);
CREATE TABLE source_binding (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  entity_kind TEXT NOT NULL,
  entity_key TEXT NOT NULL,
  repository_id TEXT REFERENCES repository(id),
  adapter TEXT NOT NULL,
  external_key TEXT NOT NULL,
  source_revision TEXT,
  content_hash TEXT,
  last_observed_at INTEGER,
  master INTEGER NOT NULL DEFAULT 0 CHECK(master IN (0,1)),
  retired_at INTEGER
);
CREATE TABLE git_observation (
  id TEXT NOT NULL PRIMARY KEY,
  repository_id TEXT NOT NULL REFERENCES repository(id),
  device_id TEXT NOT NULL REFERENCES device(id),
  observed_at INTEGER NOT NULL,
  head_commit TEXT,
  branch TEXT,
  dirty INTEGER CHECK(dirty IN (0,1)),
  changed_refs TEXT NOT NULL CHECK(json_valid(changed_refs)),
  status TEXT NOT NULL,
  source_hash TEXT
);
CREATE TABLE git_activity (
  id TEXT NOT NULL PRIMARY KEY,
  repository_id TEXT NOT NULL REFERENCES repository(id),
  activity_kind TEXT NOT NULL,
  external_key TEXT NOT NULL,
  occurred_at INTEGER NOT NULL,
  observed_at INTEGER NOT NULL,
  metadata TEXT NOT NULL CHECK(json_valid(metadata)),
  UNIQUE(repository_id,activity_kind,external_key)
);
CREATE TABLE evidence (
  id TEXT NOT NULL PRIMARY KEY,
  node_id TEXT NOT NULL REFERENCES work_node(id),
  repository_id TEXT REFERENCES repository(id),
  kind TEXT NOT NULL,
  safe_ref TEXT NOT NULL,
  content_hash TEXT,
  verification_state TEXT NOT NULL,
  recorded_at INTEGER NOT NULL,
  verified_at INTEGER,
  invalidated_at INTEGER
);
CREATE TABLE agent_report (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  external_report_id TEXT NOT NULL,
  schema_version INTEGER,
  content_hash TEXT NOT NULL,
  source TEXT NOT NULL,
  base_revision INTEGER,
  created_at INTEGER,
  received_at INTEGER NOT NULL,
  status TEXT NOT NULL,
  safe_payload TEXT CHECK(json_valid(safe_payload)),
  reason_codes TEXT NOT NULL CHECK(json_valid(reason_codes)),
  CHECK(status IN ('Received','Invalid','PendingReview','Conflict','Applied','Rejected'))
);
CREATE TABLE change_proposal (
  id TEXT NOT NULL PRIMARY KEY,
  project_id TEXT NOT NULL REFERENCES project(id),
  report_id TEXT REFERENCES agent_report(id),
  source_kind TEXT NOT NULL,
  base_revision INTEGER NOT NULL,
  status TEXT NOT NULL,
  safe_diff TEXT NOT NULL CHECK(json_valid(safe_diff)),
  source_refs TEXT NOT NULL CHECK(json_valid(source_refs)),
  created_at INTEGER NOT NULL,
  decided_at INTEGER,
  reason TEXT,
  CHECK(status IN ('PendingReview','Approved','Applying','Applied','Rejected','Conflict','Stale','Failed'))
);
CREATE TABLE writeback_intent (
  id TEXT NOT NULL PRIMARY KEY,
  proposal_id TEXT NOT NULL REFERENCES change_proposal(id),
  repository_id TEXT NOT NULL REFERENCES repository(id),
  device_id TEXT NOT NULL REFERENCES device(id),
  expected_hash TEXT NOT NULL,
  intended_hash TEXT NOT NULL,
  status TEXT NOT NULL,
  backup_ref TEXT,
  created_at INTEGER NOT NULL,
  updated_at INTEGER NOT NULL,
  attempt_count INTEGER NOT NULL DEFAULT 0,
  error_code TEXT,
  UNIQUE(proposal_id,repository_id,device_id),
  CHECK(status IN ('Prepared','FileWritten','Reconciled','Conflict','Failed'))
);
CREATE TABLE ai_request (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  project_id TEXT REFERENCES project(id),
  proposal_id TEXT REFERENCES change_proposal(id),
  provider TEXT NOT NULL,
  model TEXT,
  consent_at INTEGER,
  status TEXT NOT NULL,
  input_refs TEXT NOT NULL CHECK(json_valid(input_refs)),
  usage TEXT CHECK(json_valid(usage)),
  created_at INTEGER NOT NULL,
  finished_at INTEGER,
  error_code TEXT
);
CREATE TABLE notification_episode (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  project_id TEXT REFERENCES project(id),
  node_id TEXT REFERENCES work_node(id),
  rule_key TEXT NOT NULL,
  target_key TEXT NOT NULL,
  severity TEXT NOT NULL,
  opened_at INTEGER NOT NULL,
  last_evaluated_at INTEGER NOT NULL,
  resolved_at INTEGER,
  reason_codes TEXT NOT NULL CHECK(json_valid(reason_codes)),
  payload TEXT NOT NULL CHECK(json_valid(payload)),
  CHECK(severity IN ('Info','Warning','Critical'))
);
CREATE TABLE notification_delivery (
  id TEXT NOT NULL PRIMARY KEY,
  episode_id TEXT NOT NULL REFERENCES notification_episode(id),
  device_id TEXT NOT NULL REFERENCES device(id),
  attempted_at INTEGER NOT NULL,
  status TEXT NOT NULL,
  delivered_at INTEGER,
  acknowledged_at INTEGER,
  snooze_until INTEGER,
  reason TEXT
);
CREATE TABLE audit_event (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  device_id TEXT REFERENCES device(id),
  command_id TEXT NOT NULL,
  correlation_id TEXT NOT NULL,
  actor TEXT NOT NULL,
  source TEXT NOT NULL,
  entity_kind TEXT NOT NULL,
  entity_id TEXT NOT NULL,
  operation TEXT NOT NULL,
  occurred_at INTEGER NOT NULL,
  recorded_at INTEGER NOT NULL,
  before_json TEXT CHECK(json_valid(before_json)),
  after_json TEXT CHECK(json_valid(after_json)),
  reason TEXT
);
CREATE TABLE command_receipt (
  command_id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  request_hash TEXT NOT NULL,
  result TEXT NOT NULL CHECK(json_valid(result)),
  committed_at INTEGER NOT NULL
);
CREATE TABLE backup_record (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  created_at INTEGER NOT NULL,
  schema_version INTEGER NOT NULL,
  checksum TEXT NOT NULL,
  local_ref TEXT NOT NULL,
  verification_state TEXT NOT NULL,
  verified_at INTEGER,
  error_code TEXT
);
CREATE TABLE sync_binding (
  workspace_id TEXT NOT NULL PRIMARY KEY REFERENCES workspace(id),
  cloud_user_id TEXT NOT NULL,
  remote_dataset_id TEXT NOT NULL,
  state TEXT NOT NULL,
  connected_at INTEGER NOT NULL,
  last_sync_at INTEGER,
  last_error_code TEXT
);
CREATE TABLE sync_outbox (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  aggregate_kind TEXT NOT NULL,
  aggregate_id TEXT NOT NULL,
  base_server_revision INTEGER,
  local_revision INTEGER NOT NULL,
  payload TEXT NOT NULL CHECK(json_valid(payload)),
  payload_hash TEXT NOT NULL,
  status TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  acked_at INTEGER,
  attempt_count INTEGER NOT NULL DEFAULT 0,
  next_retry_at INTEGER,
  CHECK(status IN ('Pending','Sending','Acked','Conflict','Error'))
);
CREATE TABLE sync_entity_version (
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  aggregate_kind TEXT NOT NULL,
  aggregate_id TEXT NOT NULL,
  server_revision INTEGER NOT NULL,
  last_synced_hash TEXT NOT NULL,
  updated_at INTEGER NOT NULL,
  PRIMARY KEY(workspace_id,aggregate_kind,aggregate_id)
);
CREATE TABLE sync_cursor (
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  device_id TEXT NOT NULL REFERENCES device(id),
  cursor INTEGER NOT NULL DEFAULT 0,
  updated_at INTEGER NOT NULL,
  PRIMARY KEY(workspace_id,device_id),
  CHECK(cursor>=0)
);
CREATE TABLE sync_inbox (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  remote_change_id TEXT NOT NULL,
  remote_sequence INTEGER NOT NULL,
  payload_hash TEXT NOT NULL,
  status TEXT NOT NULL,
  received_at INTEGER NOT NULL,
  UNIQUE(workspace_id,remote_change_id),
  UNIQUE(workspace_id,remote_sequence)
);
CREATE TABLE sync_conflict (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  inbox_id TEXT REFERENCES sync_inbox(id),
  aggregate_kind TEXT NOT NULL,
  aggregate_id TEXT NOT NULL,
  base_revision INTEGER,
  remote_revision INTEGER NOT NULL,
  base_payload TEXT CHECK(json_valid(base_payload)),
  local_payload TEXT NOT NULL CHECK(json_valid(local_payload)),
  remote_payload TEXT NOT NULL CHECK(json_valid(remote_payload)),
  status TEXT NOT NULL,
  resolution TEXT CHECK(json_valid(resolution)),
  created_at INTEGER NOT NULL,
  resolved_at INTEGER,
  CHECK(status IN ('Open','Resolved','Superseded')),
  CHECK(status<>'Resolved' OR (resolved_at IS NOT NULL AND resolution IS NOT NULL))
);
CREATE TABLE tombstone (
  id TEXT NOT NULL PRIMARY KEY,
  workspace_id TEXT NOT NULL REFERENCES workspace(id),
  entity_kind TEXT NOT NULL,
  entity_id TEXT NOT NULL,
  deleted_at INTEGER NOT NULL,
  retain_until INTEGER NOT NULL,
  server_sequence INTEGER,
  reason TEXT NOT NULL,
  UNIQUE(workspace_id,entity_kind,entity_id),
  CHECK(retain_until>=deleted_at)
);
CREATE INDEX ix_project_1 ON project(workspace_id,lifecycle);
CREATE INDEX ix_project_2 ON project(workspace_id,next_review_date);
CREATE INDEX ix_work_node_1 ON work_node(project_id,kind);
CREATE INDEX ix_milestone_1 ON milestone(project_id);
CREATE INDEX ix_task_1 ON task(project_id,status);
CREATE INDEX ix_task_2 ON task(milestone_id,status);
CREATE INDEX ix_task_3 ON task(parent_task_id);
CREATE UNIQUE INDEX ix_dependency_1 ON dependency(prerequisite_node_id,dependent_node_id) WHERE retired_at IS NULL;
CREATE INDEX ix_dependency_2 ON dependency(dependent_node_id,retired_at);
CREATE INDEX ix_dependency_3 ON dependency(prerequisite_node_id,retired_at);
CREATE INDEX ix_acceptance_1 ON acceptance(node_id,accepted_at);
CREATE INDEX ix_blocker_1 ON blocker(node_id,resolved_at);
CREATE UNIQUE INDEX ix_action_item_1 ON action_item(project_id,issue_key) WHERE closed_at IS NULL;
CREATE INDEX ix_action_item_2 ON action_item(project_id,status);
CREATE INDEX ix_plan_revision_1 ON plan_revision(project_id,status);
CREATE INDEX ix_plan_milestone_1 ON plan_milestone(milestone_id,plan_revision_id);
CREATE INDEX ix_plan_leaf_1 ON plan_leaf(task_id);
CREATE INDEX ix_plan_leaf_2 ON plan_leaf(plan_milestone_id,planned_completion_exclusive);
CREATE INDEX ix_calendar_rule_1 ON calendar_rule(workspace_id,weekday,effective_from);
CREATE INDEX ix_calendar_exception_1 ON calendar_exception(workspace_id,local_date);
CREATE UNIQUE INDEX ix_allocation_revision_1 ON allocation_revision(workspace_id,week_start) WHERE status='Approved';
CREATE INDEX ix_allocation_item_1 ON allocation_item(allocation_revision_id,project_id);
CREATE INDEX ix_priority_override_1 ON priority_override(project_id,valid_from);
CREATE UNIQUE INDEX ix_daily_plan_revision_1 ON daily_plan_revision(daily_plan_id) WHERE status='Approved' OR status='Closed';
CREATE INDEX ix_daily_plan_item_1 ON daily_plan_item(node_id);
CREATE INDEX ix_daily_plan_slot_1 ON daily_plan_slot(plan_revision_id,sort_order);
CREATE INDEX ix_plan_item_outcome_1 ON plan_item_outcome(item_id,recorded_at);
CREATE UNIQUE INDEX ix_work_session_1 ON work_session(device_id) WHERE status IN ('Running','Paused');
CREATE INDEX ix_work_session_2 ON work_session(node_id,started_at);
CREATE INDEX ix_work_session_3 ON work_session(device_id,started_at);
CREATE UNIQUE INDEX ix_session_segment_1 ON session_segment(session_id) WHERE end_at IS NULL;
CREATE INDEX ix_session_segment_2 ON session_segment(session_id,start_at);
CREATE INDEX ix_checkpoint_1 ON checkpoint(project_id,node_id);
CREATE INDEX ix_checkpoint_revision_1 ON checkpoint_revision(checkpoint_id,status,version);
CREATE INDEX ix_review_record_1 ON review_record(workspace_id,kind,period_start);
CREATE INDEX ix_review_record_2 ON review_record(project_id,period_start);
CREATE INDEX ix_meaningful_activity_1 ON meaningful_activity(project_id,occurred_at);
CREATE INDEX ix_evaluation_run_1 ON evaluation_run(workspace_id,as_of);
CREATE INDEX ix_progress_snapshot_1 ON progress_snapshot(project_id,scope_kind,run_id);
CREATE INDEX ix_progress_snapshot_2 ON progress_snapshot(milestone_id,run_id);
CREATE INDEX ix_engine_result_1 ON engine_result(project_id,kind);
CREATE INDEX ix_engine_result_2 ON engine_result(node_id,kind);
CREATE INDEX ix_repository_1 ON repository(project_id);
CREATE UNIQUE INDEX ix_source_binding_1 ON source_binding(project_id,entity_kind,entity_key) WHERE master=1 AND retired_at IS NULL;
CREATE INDEX ix_source_binding_2 ON source_binding(repository_id,external_key);
CREATE INDEX ix_git_observation_1 ON git_observation(repository_id,device_id,observed_at);
CREATE INDEX ix_git_activity_1 ON git_activity(repository_id,occurred_at);
CREATE INDEX ix_evidence_1 ON evidence(node_id,verification_state);
CREATE UNIQUE INDEX ix_agent_report_1 ON agent_report(project_id,external_report_id,content_hash) WHERE project_id IS NOT NULL;
CREATE INDEX ix_agent_report_2 ON agent_report(project_id,status);
CREATE INDEX ix_change_proposal_1 ON change_proposal(project_id,status);
CREATE INDEX ix_ai_request_1 ON ai_request(workspace_id,created_at);
CREATE UNIQUE INDEX ix_notification_episode_1 ON notification_episode(workspace_id,rule_key,target_key) WHERE resolved_at IS NULL;
CREATE INDEX ix_notification_episode_2 ON notification_episode(workspace_id,resolved_at,severity);
CREATE INDEX ix_notification_delivery_1 ON notification_delivery(episode_id,device_id,attempted_at);
CREATE INDEX ix_audit_event_1 ON audit_event(workspace_id,recorded_at);
CREATE INDEX ix_audit_event_2 ON audit_event(entity_kind,entity_id,recorded_at);
CREATE INDEX ix_audit_event_3 ON audit_event(command_id);
CREATE INDEX ix_sync_outbox_1 ON sync_outbox(workspace_id,status,next_retry_at);
CREATE INDEX ix_sync_outbox_2 ON sync_outbox(aggregate_kind,aggregate_id,local_revision);
CREATE INDEX ix_sync_conflict_1 ON sync_conflict(workspace_id,status);
CREATE INDEX ix_sync_conflict_2 ON sync_conflict(aggregate_kind,aggregate_id);
COMMIT;
PRAGMA foreign_key_check;
