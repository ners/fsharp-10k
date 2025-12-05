namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7493 =
    | Foo of Foo7492
    | Bar

[<RequireQualifiedAccess>]
module Foo7493 =
    let foo: Foo7493 = Foo7493.Foo Foo7492.foo

    let tryGetFoo (foo: Foo7493) : Foo7492 option =
        match foo with
        | Foo7493.Foo foo -> Some foo
        | Foo7493.Bar -> None
