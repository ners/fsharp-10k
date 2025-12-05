namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7627 =
    | Foo of Foo7626
    | Bar

[<RequireQualifiedAccess>]
module Foo7627 =
    let foo: Foo7627 = Foo7627.Foo Foo7626.foo

    let tryGetFoo (foo: Foo7627) : Foo7626 option =
        match foo with
        | Foo7627.Foo foo -> Some foo
        | Foo7627.Bar -> None
