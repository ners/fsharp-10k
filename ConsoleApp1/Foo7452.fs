namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7452 =
    | Foo of Foo7451
    | Bar

[<RequireQualifiedAccess>]
module Foo7452 =
    let foo: Foo7452 = Foo7452.Foo Foo7451.foo

    let tryGetFoo (foo: Foo7452) : Foo7451 option =
        match foo with
        | Foo7452.Foo foo -> Some foo
        | Foo7452.Bar -> None
