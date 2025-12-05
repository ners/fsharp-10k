namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7557 =
    | Foo of Foo7556
    | Bar

[<RequireQualifiedAccess>]
module Foo7557 =
    let foo: Foo7557 = Foo7557.Foo Foo7556.foo

    let tryGetFoo (foo: Foo7557) : Foo7556 option =
        match foo with
        | Foo7557.Foo foo -> Some foo
        | Foo7557.Bar -> None
