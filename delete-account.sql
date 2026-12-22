create or replace function public.delete_own_account() returns void
language sql security definer set search_path = '' as $$
  delete from public.journals where user_id = auth.uid();
  delete from auth.users where id = auth.uid();
$$;
revoke execute on function public.delete_own_account() from public, anon;
grant execute on function public.delete_own_account() to authenticated;
