namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7518 =
    | Foo of Foo7517
    | Bar

[<RequireQualifiedAccess>]
module Foo7518 =
    let foo: Foo7518 = Foo7518.Foo Foo7517.foo

    let tryGetFoo (foo: Foo7518) : Foo7517 option =
        match foo with
        | Foo7518.Foo foo -> Some foo
        | Foo7518.Bar -> None
