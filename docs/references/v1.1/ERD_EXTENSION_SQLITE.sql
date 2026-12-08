-- PROJECT OS v1.1 additive reference DDL. NOT production EF migration.

-- Apply once to clean v1.0 reference schema after verifying backup and schema fingerprint.

-- Caller must roll back on first error. No data rewrite or runtime authority seed.

PRAGMA foreign_keys=ON;

BEGIN IMMEDIATE;

-- Marker phiên bản extension; không thay thế EF migration history.

CREATE TABLE aw_schema_info (
  id INTEGER PRIMARY KEY CHECK(id=1),
   product_version TEXT NOT NULL CHECK(product_version='1.1'),
   reference_revision INTEGER NOT NULL CHECK(reference_revision=1)
) STRICT;

-- Local runtime gate, epoch fence, designated device và recovery latch.

CREATE TABLE aw_runtime_control (
  device_id TEXT PRIMARY KEY NOT NULL REFERENCES device(id),
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   epoch INTEGER NOT NULL DEFAULT 0 CHECK(epoch>=0),
   managed_enabled INTEGER NOT NULL DEFAULT 0 CHECK(managed_enabled IN (0,1)),
   designated INTEGER NOT NULL DEFAULT 0 CHECK(designated IN (0,1)),
   stop_latched INTEGER NOT NULL DEFAULT 0 CHECK(stop_latched IN (0,1)),
   recovery_latched INTEGER NOT NULL DEFAULT 1 CHECK(recovery_latched IN (0,1)),
   max_global_runs INTEGER NOT NULL DEFAULT 1 CHECK(max_global_runs>0),
   max_queue_entries INTEGER NOT NULL DEFAULT 20 CHECK(max_queue_entries>0),
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(managed_enabled=0 OR designated=1)
) STRICT;

-- Versioned mode/policy/strategy theo global, project, task; history append-only.

CREATE TABLE aw_policy_revision (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   scope TEXT NOT NULL CHECK(scope IN ('Global','Project','Task')),
   scope_key TEXT NOT NULL,
   project_id TEXT REFERENCES project(id),
   task_id TEXT,
   version INTEGER NOT NULL CHECK(version>0),
   mode TEXT NOT NULL CHECK(mode IN ('Manual','SemiAuto','Inherit')),
   dispatch_policy TEXT NOT NULL CHECK(dispatch_policy IN ('SingleTask','AutoPrepareNext','ApprovedTaskQueue','Inherit')),
   session_strategy TEXT NOT NULL CHECK(session_strategy IN ('Recommended','New','PreferResume','Inherit')),
   limits_json TEXT NOT NULL CHECK(json_valid(limits_json) AND json_type(limits_json)='object'),
   actor TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   reason TEXT NOT NULL,
   UNIQUE(workspace_id,scope,scope_key,version),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   CHECK((scope='Global' AND scope_key=workspace_id AND project_id IS NULL AND task_id IS NULL AND mode<>'Inherit' AND dispatch_policy<>'Inherit' AND session_strategy<>'Inherit') OR
   (scope='Project' AND project_id IS NOT NULL AND scope_key=project_id AND task_id IS NULL) OR
   (scope='Task' AND project_id IS NOT NULL AND task_id IS NOT NULL AND scope_key=task_id))
) STRICT;

-- Local generation fence for material mode/config/task authority changes.

CREATE TABLE aw_task_fence (
  device_id TEXT NOT NULL REFERENCES device(id),
   task_id TEXT NOT NULL,
   project_id TEXT NOT NULL,
   generation INTEGER NOT NULL DEFAULT 0 CHECK(generation>=0),
   updated_at INTEGER NOT NULL,
   reason TEXT NOT NULL,
   PRIMARY KEY(device_id,task_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id)
) STRICT;

-- Agent identity do owner quản lý.

CREATE TABLE aw_profile (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   name TEXT NOT NULL,
   archived_at INTEGER,
   created_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(id,workspace_id)
) STRICT;

-- Profile version: role/provider/model preference và permission preset không phải grant.

CREATE TABLE aw_profile_revision (
  id TEXT PRIMARY KEY NOT NULL,
   profile_id TEXT NOT NULL REFERENCES aw_profile(id),
   version INTEGER NOT NULL CHECK(version>0),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   provider_key TEXT NOT NULL,
   preferred_model TEXT,
   allowed_projects_json TEXT NOT NULL CHECK(json_valid(allowed_projects_json) AND json_type(allowed_projects_json)='array'),
   preset_json TEXT NOT NULL CHECK(json_valid(preset_json) AND json_type(preset_json)='object'),
   limits_json TEXT NOT NULL CHECK(json_valid(limits_json) AND json_type(limits_json)='object'),
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   UNIQUE(profile_id,version)
) STRICT;

-- Capability đã quan sát theo device/adapter version/auth/OS.

CREATE TABLE aw_capability_snapshot (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   provider_key TEXT NOT NULL,
   adapter_version TEXT NOT NULL,
   platform_version TEXT NOT NULL,
   credential_ref TEXT,
   verification TEXT NOT NULL CHECK(verification IN ('Verified','Unsupported','Unknown','Failed')),
   capabilities_json TEXT NOT NULL CHECK(json_valid(capabilities_json) AND json_type(capabilities_json)='object'),
   observed_at INTEGER NOT NULL,
   expires_at INTEGER NOT NULL CHECK(expires_at>observed_at),
   evidence_ref TEXT,
   reason TEXT
) STRICT;

-- Canonical root/path identity, repository, device và branch/worktree local.

CREATE TABLE aw_workspace_binding (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL REFERENCES project(id),
   repository_id TEXT REFERENCES repository(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   canonical_root_key TEXT NOT NULL,
   root_path TEXT NOT NULL,
   path_identity_json TEXT NOT NULL CHECK(json_valid(path_identity_json) AND json_type(path_identity_json)='object'),
   branch_ref TEXT,
   worktree_ref TEXT,
   allowed_roots_json TEXT NOT NULL CHECK(json_valid(allowed_roots_json) AND json_type(allowed_roots_json)='array'),
   status TEXT NOT NULL CHECK(status IN ('Verified','Unverified','Conflict','Retired')),
   verified_at INTEGER,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(id,project_id,device_id),
   UNIQUE(device_id,canonical_root_key,project_id)
) STRICT;

-- Pin immutable cho source + relevant inputs; có dirty/untracked, không chỉ HEAD.

CREATE TABLE aw_artifact (
  id TEXT PRIMARY KEY NOT NULL,
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   project_id TEXT NOT NULL REFERENCES project(id),
   parent_artifact_id TEXT REFERENCES aw_artifact(id),
   kind TEXT NOT NULL CHECK(kind IN ('GitSnapshot','FileSnapshot')),
   head_commit TEXT,
   manifest_hash TEXT NOT NULL,
   manifest_json TEXT NOT NULL CHECK(json_valid(manifest_json) AND json_type(manifest_json)='object'),
   snapshot_ref TEXT,
   verification TEXT NOT NULL CHECK(verification IN ('Verified','Unverified','Conflict')),
   observed_at INTEGER NOT NULL,
   verified_at INTEGER,
   UNIQUE(id,project_id),
   CHECK(verification<>'Verified' OR verified_at IS NOT NULL)
) STRICT;

-- Normalized manifest items để truy xuất và kiểm tra scope.

CREATE TABLE aw_artifact_entry (
  id TEXT PRIMARY KEY NOT NULL,
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   relative_ref TEXT NOT NULL,
   entry_kind TEXT NOT NULL CHECK(entry_kind IN ('Source','Dirty','Untracked','Deleted','Fixture','Config','Toolchain','Other')),
   content_hash TEXT,
   byte_count INTEGER CHECK(byte_count>=0),
   UNIQUE(artifact_id,relative_ref,entry_kind),
   CHECK(entry_kind='Deleted' OR content_hash IS NOT NULL)
) STRICT;

-- Role chain versioned, finite, same core task identity.

CREATE TABLE aw_chain (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   version INTEGER NOT NULL CHECK(version>0),
   base_task_revision INTEGER NOT NULL CHECK(base_task_revision>=0),
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   definition_hash TEXT NOT NULL,
   UNIQUE(task_id,version),
   UNIQUE(id,task_id,project_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id)
) STRICT;

-- Stage trong chain với role/order/evidence/recipe inputs.

CREATE TABLE aw_stage (
  id TEXT PRIMARY KEY NOT NULL,
   chain_id TEXT NOT NULL REFERENCES aw_chain(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   required INTEGER NOT NULL CHECK(required IN (0,1)),
   specification_json TEXT NOT NULL CHECK(json_valid(specification_json) AND json_type(specification_json)='object'),
   UNIQUE(chain_id,ordinal),
   UNIQUE(id,chain_id)
) STRICT;

-- Stage DAG edges trong một chain revision.

CREATE TABLE aw_stage_dependency (
  chain_id TEXT NOT NULL REFERENCES aw_chain(id),
   predecessor_id TEXT NOT NULL,
   successor_id TEXT NOT NULL,
   PRIMARY KEY(chain_id,predecessor_id,successor_id),
   FOREIGN KEY(predecessor_id,chain_id) REFERENCES aw_stage(id,chain_id),
   FOREIGN KEY(successor_id,chain_id) REFERENCES aw_stage(id,chain_id),
   CHECK(predecessor_id<>successor_id)
) STRICT;

-- Phân công stage generation; một task có nhiều assignment.

CREATE TABLE aw_assignment (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   chain_id TEXT NOT NULL,
   stage_id TEXT NOT NULL,
   generation INTEGER NOT NULL CHECK(generation>0),
   supersedes_id TEXT REFERENCES aw_assignment(id),
   profile_revision_id TEXT NOT NULL REFERENCES aw_profile_revision(id),
   binding_id TEXT REFERENCES aw_workspace_binding(id),
   input_artifact_id TEXT REFERENCES aw_artifact(id),
   base_task_revision INTEGER NOT NULL CHECK(base_task_revision>=0),
   base_plan_revision_id TEXT REFERENCES plan_revision(id),
   execution_mode TEXT NOT NULL CHECK(execution_mode IN ('Manual','SemiAuto')),
   policy_provenance_json TEXT NOT NULL CHECK(json_valid(policy_provenance_json)),
   scope_json TEXT NOT NULL CHECK(json_valid(scope_json) AND json_type(scope_json)='object'),
   status TEXT NOT NULL CHECK(status IN ('Draft','AwaitingApproval','Assigned','Active','AwaitingReview','ReworkRequired','Closed','Cancelled','Blocked')),
   outcome TEXT NOT NULL DEFAULT 'Pending' CHECK(outcome IN ('Pending','Completed','Rejected','Failed','Superseded','Cancelled')),
   actor TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   reason TEXT,
   FOREIGN KEY(chain_id,task_id,project_id) REFERENCES aw_chain(id,task_id,project_id),
   FOREIGN KEY(stage_id,chain_id) REFERENCES aw_stage(id,chain_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   UNIQUE(stage_id,generation),
   UNIQUE(id,task_id,project_id),
   CHECK(status NOT IN ('Closed','Cancelled') OR outcome<>'Pending')
) STRICT;

-- Owner/report attestation cho external manual session.

CREATE TABLE aw_manual_observation (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   state TEXT NOT NULL CHECK(state IN ('NotStarted','ReportedActive','ReportReceived','Unknown')),
   source TEXT NOT NULL CHECK(source IN ('Owner','Report')),
   report_id TEXT REFERENCES agent_report(id),
   observed_at INTEGER NOT NULL,
   recorded_at INTEGER NOT NULL,
   note TEXT,
   CHECK(source<>'Report' OR report_id IS NOT NULL)
) STRICT;

-- Identity của template theo role.

CREATE TABLE aw_prompt_template (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   name TEXT NOT NULL,
   retired_at INTEGER,
   created_at INTEGER NOT NULL
) STRICT;

-- Immutable template revision and renderer version.

CREATE TABLE aw_prompt_revision (
  id TEXT PRIMARY KEY NOT NULL,
   template_id TEXT NOT NULL REFERENCES aw_prompt_template(id),
   version INTEGER NOT NULL CHECK(version>0),
   renderer_version TEXT NOT NULL,
   template_hash TEXT NOT NULL,
   content_ref TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   UNIQUE(template_id,version)
) STRICT;

-- Immutable revision of packet/prompt for assignment, hash exact transmitted bytes.

CREATE TABLE aw_context_packet (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   version INTEGER NOT NULL CHECK(version>0),
   prompt_revision_id TEXT NOT NULL REFERENCES aw_prompt_revision(id),
   artifact_id TEXT REFERENCES aw_artifact(id),
   checkpoint_revision_id TEXT REFERENCES checkpoint_revision(id),
   task_revision INTEGER NOT NULL CHECK(task_revision>=0),
   plan_revision_id TEXT REFERENCES plan_revision(id),
   rule_version TEXT NOT NULL,
   source_set_hash TEXT NOT NULL,
   packet_hash TEXT NOT NULL,
   prompt_hash TEXT NOT NULL,
   packet_ref TEXT NOT NULL,
   prompt_ref TEXT NOT NULL,
   byte_count INTEGER NOT NULL CHECK(byte_count>=0),
   readiness TEXT NOT NULL CHECK(readiness IN ('Ready','NotReady')),
   summary_json TEXT NOT NULL CHECK(json_valid(summary_json) AND json_type(summary_json)='object'),
   created_at INTEGER NOT NULL,
   UNIQUE(assignment_id,version),
   UNIQUE(id,assignment_id)
) STRICT;

-- Selected refs with provenance + revision/hash + span + mandatory flag.

CREATE TABLE aw_context_source (
  id TEXT PRIMARY KEY NOT NULL,
   packet_id TEXT NOT NULL REFERENCES aw_context_packet(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   source_kind TEXT NOT NULL,
   safe_ref TEXT NOT NULL,
   source_revision TEXT,
   source_hash TEXT,
   span_json TEXT NOT NULL CHECK(json_valid(span_json)),
   mandatory INTEGER NOT NULL CHECK(mandatory IN (0,1)),
   selection_reason TEXT NOT NULL,
   UNIQUE(packet_id,ordinal),
   CHECK(mandatory=0 OR source_revision IS NOT NULL OR source_hash IS NOT NULL)
) STRICT;

-- Ordered local dispatch group, immutable membership when approved.

CREATE TABLE aw_queue (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   policy TEXT NOT NULL CHECK(policy IN ('SingleTask','AutoPrepareNext','ApprovedTaskQueue')),
   state TEXT NOT NULL CHECK(state IN ('Draft','Approved','Active','Paused','Blocked','Completed','Cancelled')),
   order_hash TEXT,
   independent_skip INTEGER NOT NULL DEFAULT 0 CHECK(independent_skip IN (0,1)),
   pause_reason TEXT,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(state IN ('Draft','Cancelled') OR order_hash IS NOT NULL)
) STRICT;

-- Durable request to launch/resume, independent state and generation.

CREATE TABLE aw_intent (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   queue_id TEXT NOT NULL REFERENCES aw_queue(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   packet_id TEXT,
   session_strategy TEXT NOT NULL CHECK(session_strategy IN ('New','Resume')),
   requested_session_id TEXT REFERENCES aw_session(id),
   state TEXT NOT NULL CHECK(state IN ('Draft','AwaitingApproval','Queued','Claimed','Launching','Dispatched','Paused','Blocked','Cancelled','NeedsReconciliation','Finished')),
   claim_generation INTEGER NOT NULL DEFAULT 0 CHECK(claim_generation>=0),
   claimed_by TEXT,
   claimed_at INTEGER,
   launch_marker_at INTEGER,
   reason TEXT,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(queue_id,ordinal),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK((session_strategy='New' AND requested_session_id IS NULL) OR (session_strategy='Resume' AND requested_session_id IS NOT NULL)),
   CHECK(state NOT IN ('Claimed','Launching','Dispatched','NeedsReconciliation','Finished') OR (claim_generation>0 AND claimed_at IS NOT NULL)),
   CHECK(state NOT IN ('Launching','Dispatched') OR launch_marker_at IS NOT NULL)
) STRICT;

-- Device-local owner approval, pinned scope and finite limits.

CREATE TABLE aw_grant (
  id TEXT PRIMARY KEY NOT NULL,
   queue_id TEXT NOT NULL REFERENCES aw_queue(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   scope_type TEXT NOT NULL CHECK(scope_type IN ('SingleIntent','RoleChain','ExplicitQueue')),
   state TEXT NOT NULL CHECK(state IN ('Draft','Active','Revoked','Expired','Exhausted','Invalidated')),
   owner_actor TEXT NOT NULL,
   preview_hash TEXT NOT NULL,
   scope_hash TEXT NOT NULL,
   policy_json TEXT NOT NULL CHECK(json_valid(policy_json) AND json_type(policy_json)='object'),
   max_attempts INTEGER NOT NULL CHECK(max_attempts>0),
   max_dispatches INTEGER NOT NULL CHECK(max_dispatches>0 AND max_dispatches<=max_attempts),
   max_pre_effect_retries INTEGER NOT NULL DEFAULT 0 CHECK(max_pre_effect_retries>=0),
   max_automatic_rework INTEGER NOT NULL DEFAULT 0 CHECK(max_automatic_rework>=0),
   per_run_wall_seconds INTEGER NOT NULL CHECK(per_run_wall_seconds>0),
   total_wall_seconds INTEGER NOT NULL CHECK(total_wall_seconds>=per_run_wall_seconds),
   approved_at INTEGER,
   expires_at INTEGER NOT NULL,
   ended_at INTEGER,
   created_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   reason TEXT,
   UNIQUE(id,queue_id),
   CHECK(expires_at>created_at),
   CHECK(approved_at IS NULL OR (approved_at>=created_at AND expires_at>approved_at)),
   CHECK(state<>'Active' OR approved_at IS NOT NULL),
   CHECK(scope_type<>'SingleIntent' OR max_dispatches=1)
) STRICT;

-- Finite allowlist of approved intents with exact packet OR bounded recipe.

CREATE TABLE aw_grant_member (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   intent_id TEXT NOT NULL REFERENCES aw_intent(id),
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   profile_revision_id TEXT NOT NULL REFERENCES aw_profile_revision(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   packet_id TEXT,
   packet_hash TEXT,
   prompt_hash TEXT,
   recipe_json TEXT CHECK(json_valid(recipe_json) AND json_type(recipe_json)='object'),
   recipe_hash TEXT,
   permissions_json TEXT NOT NULL CHECK(json_valid(permissions_json) AND json_type(permissions_json)='object'),
   binding_hash TEXT NOT NULL,
   task_fence_generation INTEGER NOT NULL CHECK(task_fence_generation>=0),
   UNIQUE(grant_id,intent_id),
   UNIQUE(id,grant_id,intent_id),
   FOREIGN KEY(intent_id,assignment_id) REFERENCES aw_intent(id,assignment_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK((packet_id IS NOT NULL AND packet_hash IS NOT NULL AND prompt_hash IS NOT NULL AND recipe_json IS NULL AND recipe_hash IS NULL) OR
   (packet_id IS NULL AND packet_hash IS NULL AND prompt_hash IS NULL AND recipe_json IS NOT NULL AND recipe_hash IS NOT NULL))
) STRICT;

-- Provider session identity; local, can host several attempts, one task/role/device/workspace.

CREATE TABLE aw_session (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   device_id TEXT NOT NULL REFERENCES device(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   provider_key TEXT NOT NULL,
   provider_session_ref TEXT NOT NULL,
   identity_fingerprint TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   last_observed_at INTEGER,
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   UNIQUE(device_id,provider_key,identity_fingerprint)
) STRICT;

-- Managed attempt/run; reservation begins before external call.

CREATE TABLE aw_run (
  id TEXT PRIMARY KEY NOT NULL,
   intent_id TEXT NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   member_id TEXT NOT NULL,
   assignment_id TEXT NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   project_id TEXT NOT NULL REFERENCES project(id),
   task_id TEXT NOT NULL,
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   attempt_no INTEGER NOT NULL CHECK(attempt_no>0),
   task_fence_generation INTEGER NOT NULL CHECK(task_fence_generation>=0),
   dispatch_key TEXT NOT NULL,
   packet_id TEXT NOT NULL,
   capability_id TEXT NOT NULL REFERENCES aw_capability_snapshot(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   session_id TEXT REFERENCES aw_session(id),
   state TEXT NOT NULL CHECK(state IN ('Starting','Running','WaitingOwner','Cancelling','Unknown','Succeeded','Failed','Cancelled','Interrupted')),
   effect_state TEXT NOT NULL CHECK(effect_state IN ('NotInvoked','MayHaveEffect','VerifiedStarted','VerifiedNoEffect','VerifiedEnded')),
   slot_released_at INTEGER,
   slot_release_ref TEXT,
   claimed_at INTEGER NOT NULL,
   launch_marker_at INTEGER,
   started_at INTEGER,
   ended_at INTEGER,
   last_observed_at INTEGER,
   terminal_evidence_ref TEXT,
   elapsed_seconds INTEGER CHECK(elapsed_seconds>=0),
   elapsed_provenance TEXT,
   process_identity_json TEXT CHECK(json_valid(process_identity_json) AND json_type(process_identity_json)='object'),
   actual_model TEXT,
   exit_code INTEGER,
   reason TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(intent_id,attempt_no),
   UNIQUE(device_id,dispatch_key),
   UNIQUE(id,grant_id),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(member_id,grant_id,intent_id) REFERENCES aw_grant_member(id,grant_id,intent_id),
   FOREIGN KEY(intent_id,assignment_id) REFERENCES aw_intent(id,assignment_id),
   FOREIGN KEY(assignment_id,task_id,project_id) REFERENCES aw_assignment(id,task_id,project_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK(ended_at IS NULL OR ended_at>=claimed_at),
   CHECK(elapsed_seconds IS NULL OR elapsed_provenance IS NOT NULL),
   CHECK(state NOT IN ('Succeeded','Failed','Cancelled','Interrupted') OR (ended_at IS NOT NULL AND terminal_evidence_ref IS NOT NULL AND effect_state IN ('VerifiedNoEffect','VerifiedEnded'))),
   CHECK(state<>'Succeeded' OR effect_state='VerifiedEnded'),
   CHECK(slot_released_at IS NULL OR (state IN ('Succeeded','Failed','Cancelled','Interrupted') AND slot_release_ref IS NOT NULL AND slot_released_at>=ended_at))
) STRICT;

-- Append-only provider/app observations; correlation and replay detection.

CREATE TABLE aw_run_event (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   event_key TEXT NOT NULL,
   content_hash TEXT NOT NULL,
   event_kind TEXT NOT NULL,
   source TEXT NOT NULL,
   provider_seq INTEGER,
   provider_at INTEGER,
   observed_at INTEGER NOT NULL,
   recorded_at INTEGER NOT NULL,
   safe_payload TEXT NOT NULL CHECK(json_valid(safe_payload)),
   UNIQUE(run_id,source,event_key)
) STRICT;

-- Stop, permission request, owner response and correlation.

CREATE TABLE aw_run_control (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   kind TEXT NOT NULL CHECK(kind IN ('Stop','Permission','Input','Auth','Takeover')),
   request_key TEXT NOT NULL,
   request_hash TEXT NOT NULL,
   safe_request_json TEXT NOT NULL CHECK(json_valid(safe_request_json)),
   state TEXT NOT NULL CHECK(state IN ('Pending','Approved','Denied','Requested','Verified','Unknown','Expired')),
   requested_at INTEGER NOT NULL,
   resolved_at INTEGER,
   owner_actor TEXT,
   response_ref TEXT,
   reason TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(run_id,request_key)
) STRICT;

-- Cooperative writer claim for canonical mutable root, managed or manual.

CREATE TABLE aw_writer_lease (
  id TEXT PRIMARY KEY NOT NULL,
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   canonical_root_key TEXT NOT NULL,
   run_id TEXT REFERENCES aw_run(id),
   manual_assignment_id TEXT REFERENCES aw_assignment(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   state TEXT NOT NULL CHECK(state IN ('Held','Unknown','Released')),
   acquired_at INTEGER NOT NULL,
   released_at INTEGER,
   release_evidence_ref TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK((run_id IS NOT NULL AND manual_assignment_id IS NULL) OR (run_id IS NULL AND manual_assignment_id IS NOT NULL)),
   CHECK((state='Released' AND released_at IS NOT NULL AND released_at>=acquired_at AND release_evidence_ref IS NOT NULL) OR (state<>'Released' AND released_at IS NULL))
) STRICT;

-- Finite grant dimension: attempts, wall, optional tokens/cost; hard vs soft.

CREATE TABLE aw_budget_limit (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   dimension TEXT NOT NULL CHECK(dimension IN ('Attempts','WallSeconds','Tokens','CostMicros')),
   unit_key TEXT NOT NULL,
   cap_units INTEGER NOT NULL CHECK(cap_units>0),
   enforcement TEXT NOT NULL CHECK(enforcement IN ('DispatchBound','Hard','Soft')),
   basis_json TEXT NOT NULL CHECK(json_valid(basis_json) AND json_type(basis_json)='object'),
   UNIQUE(grant_id,dimension,unit_key),
   UNIQUE(id,grant_id),
   CHECK((dimension='Attempts' AND unit_key='count' AND enforcement='DispatchBound') OR
   (dimension='WallSeconds' AND unit_key='seconds' AND enforcement='DispatchBound') OR
   (dimension='Tokens' AND unit_key='tokens' AND enforcement IN ('Hard','Soft')) OR
   (dimension='CostMicros' AND length(unit_key)=3 AND unit_key=upper(unit_key) AND enforcement IN ('Hard','Soft')))
) STRICT;

-- Per attempt/dimension ledger: committed spend plus outstanding hold, exact atomic units.

CREATE TABLE aw_budget_reservation (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   limit_id TEXT NOT NULL,
   run_id TEXT NOT NULL,
   initial_units INTEGER NOT NULL CHECK(initial_units>0),
   spent_units INTEGER NOT NULL DEFAULT 0 CHECK(spent_units>=0),
   reserved_units INTEGER NOT NULL CHECK(reserved_units>=0),
   state TEXT NOT NULL CHECK(state IN ('Held','Uncertain','Settled')),
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   settlement_ref TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(limit_id,run_id),
   FOREIGN KEY(limit_id,grant_id) REFERENCES aw_budget_limit(id,grant_id),
   FOREIGN KEY(run_id,grant_id) REFERENCES aw_run(id,grant_id),
   CHECK(state<>'Settled' OR (reserved_units=0 AND settlement_ref IS NOT NULL))
) STRICT;

-- Raw normalized telemetry, actual/estimated/unknown; per metric, source and counter epoch.

CREATE TABLE aw_usage_event (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   source TEXT NOT NULL,
   event_key TEXT NOT NULL,
   content_hash TEXT NOT NULL,
   metric TEXT NOT NULL,
   counter_epoch TEXT NOT NULL,
   counter_kind TEXT NOT NULL CHECK(counter_kind IN ('Delta','Cumulative','Final')),
   quality TEXT NOT NULL CHECK(quality IN ('Actual','Estimated','Unknown')),
   units_int INTEGER CHECK(units_int>=0),
   amount_decimal TEXT,
   currency TEXT,
   basis_json TEXT NOT NULL CHECK(json_valid(basis_json)),
   observed_at INTEGER NOT NULL,
   provider_seq INTEGER,
   UNIQUE(run_id,source,event_key,metric,counter_epoch),
   CHECK((quality='Unknown' AND units_int IS NULL AND amount_decimal IS NULL) OR
   (quality<>'Unknown' AND ((units_int IS NOT NULL AND amount_decimal IS NULL AND currency IS NULL) OR (units_int IS NULL AND amount_decimal IS NOT NULL AND currency IS NOT NULL AND length(currency)=3))))
) STRICT;

-- Link existing agent_report to optional assignment/run/artifact; validation extension.

CREATE TABLE aw_report_link (
  report_id TEXT PRIMARY KEY NOT NULL REFERENCES agent_report(id),
   assignment_id TEXT REFERENCES aw_assignment(id),
   run_id TEXT,
   artifact_id TEXT REFERENCES aw_artifact(id),
   validation TEXT NOT NULL CHECK(validation IN ('Received','Validated','Invalid','Conflict','Stale','NeedsReview')),
   reasons_json TEXT NOT NULL CHECK(json_valid(reasons_json)),
   reviewed_at INTEGER,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id),
   CHECK(run_id IS NULL OR assignment_id IS NOT NULL)
) STRICT;

-- Immutable validated role result for exact artifact/generation.

CREATE TABLE aw_stage_result (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   run_id TEXT,
   report_id TEXT REFERENCES agent_report(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   result_version INTEGER NOT NULL CHECK(result_version>0),
   outcome TEXT NOT NULL CHECK(outcome IN ('Completed','Rejected','Failed','Superseded','Cancelled')),
   validation TEXT NOT NULL CHECK(validation IN ('Validated','Invalid','Stale','NeedsReview')),
   findings_json TEXT NOT NULL CHECK(json_valid(findings_json)),
   tests_json TEXT NOT NULL CHECK(json_valid(tests_json)),
   coverage_json TEXT NOT NULL CHECK(json_valid(coverage_json)),
   decided_by TEXT NOT NULL,
   decided_at INTEGER NOT NULL,
   UNIQUE(assignment_id,result_version),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id)
) STRICT;

-- Append-only evidence applicability/staleness decisions.

CREATE TABLE aw_result_invalidation (
  id TEXT PRIMARY KEY NOT NULL,
   result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   new_artifact_id TEXT REFERENCES aw_artifact(id),
   disposition TEXT NOT NULL CHECK(disposition IN ('Stale','RevalidatedForArtifact')),
   reason TEXT NOT NULL,
   evidence_ref TEXT NOT NULL,
   actor TEXT NOT NULL,
   recorded_at INTEGER NOT NULL,
   CHECK(disposition<>'RevalidatedForArtifact' OR new_artifact_id IS NOT NULL)
) STRICT;

-- Bàn giao result + artifact sang target assignment generation.

CREATE TABLE aw_handoff (
  id TEXT PRIMARY KEY NOT NULL,
   source_assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   source_result_id TEXT NOT NULL,
   source_run_id TEXT,
   target_assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   handoff_key TEXT NOT NULL UNIQUE,
   payload_hash TEXT NOT NULL,
   safe_summary_json TEXT NOT NULL CHECK(json_valid(safe_summary_json)),
   created_at INTEGER NOT NULL,
   FOREIGN KEY(source_result_id,source_assignment_id) REFERENCES aw_stage_result(id,assignment_id),
   FOREIGN KEY(source_run_id,source_assignment_id) REFERENCES aw_run(id,assignment_id),
   CHECK(source_assignment_id<>target_assignment_id)
) STRICT;

-- Role result ↔ core evidence; references, not duplicated acceptance.

CREATE TABLE aw_evidence_link (
  result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   evidence_id TEXT NOT NULL REFERENCES evidence(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   purpose TEXT NOT NULL,
   PRIMARY KEY(result_id,evidence_id,purpose)
) STRICT;

-- Owner core acceptance ↔ reviewed artifact and stage results.

CREATE TABLE aw_acceptance_link (
  acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
   result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   packet_hash TEXT,
   package_hash TEXT NOT NULL,
   PRIMARY KEY(acceptance_id,result_id)
) STRICT;

-- Optional provenance of core checkpoint revision from Agent assignment/report/run.

CREATE TABLE aw_checkpoint_link (
  checkpoint_revision_id TEXT PRIMARY KEY NOT NULL REFERENCES checkpoint_revision(id),
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   run_id TEXT,
   report_id TEXT REFERENCES agent_report(id),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id)
) STRICT;

-- Durable unknown launch/writer/permission/report/budget conflict and owner resolution.

CREATE TABLE aw_recovery_case (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   intent_id TEXT REFERENCES aw_intent(id),
   run_id TEXT REFERENCES aw_run(id),
   lease_id TEXT REFERENCES aw_writer_lease(id),
   kind TEXT NOT NULL,
   reason_code TEXT NOT NULL,
   state TEXT NOT NULL CHECK(state IN ('Open','Reconciling','Resolved','Isolated')),
   observed_json TEXT NOT NULL CHECK(json_valid(observed_json)),
   created_at INTEGER NOT NULL,
   resolved_at INTEGER,
   resolution_ref TEXT,
   actor TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(state NOT IN ('Resolved','Isolated') OR (resolved_at IS NOT NULL AND resolution_ref IS NOT NULL AND actor IS NOT NULL))
) STRICT;

-- Bounded protected local raw payload/log content metadata, retention tracking.

CREATE TABLE aw_diagnostic_blob (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   run_id TEXT REFERENCES aw_run(id),
   kind TEXT NOT NULL,
   protected_ref TEXT NOT NULL UNIQUE,
   content_hash TEXT NOT NULL,
   byte_count INTEGER NOT NULL CHECK(byte_count>=0),
   redacted INTEGER NOT NULL CHECK(redacted IN (0,1)),
   created_at INTEGER NOT NULL,
   retain_until INTEGER,
   pruned_at INTEGER,
   CHECK(retain_until IS NULL OR retain_until>=created_at),
   CHECK(pruned_at IS NULL OR pruned_at>=created_at)
) STRICT;

-- Reuse core ai_request/change_proposal for AI PM; extension context only.

CREATE TABLE aw_pm_proposal_link (
  proposal_id TEXT PRIMARY KEY NOT NULL REFERENCES change_proposal(id),
   request_id TEXT REFERENCES ai_request(id),
   assignment_id TEXT REFERENCES aw_assignment(id),
   kind TEXT NOT NULL CHECK(kind IN ('Assignment','RoleChain','Breakdown','Blocker','Summary','NextAction','Rework')),
   source_revision_hash TEXT NOT NULL,
   created_at INTEGER NOT NULL
) STRICT;

CREATE UNIQUE INDEX aw_one_designated_local ON aw_runtime_control(workspace_id) WHERE designated=1;

CREATE INDEX aw_capability_recent ON aw_capability_snapshot(device_id,provider_key,observed_at DESC);

CREATE INDEX aw_artifact_history ON aw_artifact(binding_id,observed_at DESC);

CREATE INDEX aw_assignment_task ON aw_assignment(task_id,status,updated_at DESC);

CREATE INDEX aw_assignment_board ON aw_assignment(project_id,status,updated_at DESC);

CREATE INDEX aw_manual_history ON aw_manual_observation(assignment_id,observed_at DESC);

CREATE INDEX aw_intent_queue_scan ON aw_intent(queue_id,state,ordinal);

CREATE INDEX aw_grant_active ON aw_grant(device_id,state,expires_at);

CREATE UNIQUE INDEX aw_one_held_attempt_per_intent ON aw_run(intent_id) WHERE slot_released_at IS NULL;

CREATE UNIQUE INDEX aw_one_effectful_attempt ON aw_run(intent_id) WHERE effect_state IN ('VerifiedStarted','VerifiedEnded');

CREATE INDEX aw_device_held_runs ON aw_run(device_id,project_id) WHERE slot_released_at IS NULL;

CREATE INDEX aw_assignment_runs ON aw_run(assignment_id,claimed_at DESC);

CREATE INDEX aw_session_runs ON aw_run(session_id,claimed_at DESC);

CREATE INDEX aw_run_event_time ON aw_run_event(run_id,recorded_at,id);

CREATE UNIQUE INDEX aw_one_writer_root ON aw_writer_lease(device_id,canonical_root_key) WHERE state IN ('Held','Unknown');

CREATE INDEX aw_lease_run ON aw_writer_lease(run_id,state);

CREATE INDEX aw_budget_ledger ON aw_budget_reservation(limit_id,state);

CREATE INDEX aw_usage_metric ON aw_usage_event(run_id,metric,counter_epoch,observed_at);

CREATE INDEX aw_report_assignment ON aw_report_link(assignment_id,validation);

CREATE INDEX aw_handoff_target ON aw_handoff(target_assignment_id,created_at DESC);

CREATE INDEX aw_recovery_open ON aw_recovery_case(device_id,state,created_at);

CREATE INDEX aw_policy_lookup ON aw_policy_revision(workspace_id,scope,scope_key,version DESC);

CREATE INDEX aw_queue_device_state ON aw_queue(device_id,state,updated_at);

CREATE INDEX aw_context_assignment ON aw_context_packet(assignment_id,created_at DESC);

CREATE INDEX aw_result_artifact ON aw_stage_result(artifact_id,decided_at);

CREATE INDEX aw_blob_retention ON aw_diagnostic_blob(device_id,retain_until) WHERE pruned_at IS NULL;

CREATE TRIGGER aw_no_retry_after_possible_effect BEFORE INSERT ON aw_run
WHEN EXISTS(SELECT 1 FROM aw_run WHERE intent_id=NEW.intent_id AND (effect_state<>'VerifiedNoEffect' OR slot_released_at IS NULL))
BEGIN SELECT RAISE(ABORT,'prior attempt not verified no-effect and released'); END;

CREATE TRIGGER aw_run_terminal_immutable BEFORE UPDATE OF state, effect_state, terminal_evidence_ref, ended_at ON aw_run
WHEN OLD.state IN ('Succeeded','Failed','Cancelled','Interrupted') AND
 (NEW.state IS NOT OLD.state OR NEW.effect_state IS NOT OLD.effect_state OR NEW.terminal_evidence_ref IS NOT OLD.terminal_evidence_ref OR NEW.ended_at IS NOT OLD.ended_at)
BEGIN SELECT RAISE(ABORT,'terminal run history immutable'); END;

CREATE TRIGGER aw_managed_lease_release_guard BEFORE UPDATE OF state ON aw_writer_lease
WHEN OLD.state<>'Released' AND NEW.state='Released' AND OLD.run_id IS NOT NULL AND NOT EXISTS(
 SELECT 1 FROM aw_run WHERE id=OLD.run_id AND state IN ('Succeeded','Failed','Cancelled','Interrupted') AND effect_state IN ('VerifiedNoEffect','VerifiedEnded'))
BEGIN SELECT RAISE(ABORT,'managed release requires terminal run evidence'); END;

INSERT INTO aw_schema_info(id,product_version,reference_revision) VALUES(1,'1.1',1);

COMMIT;

PRAGMA foreign_key_check;
