namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7474 =
    | Foo of Foo7473
    | Bar

[<RequireQualifiedAccess>]
module Foo7474 =
    let foo: Foo7474 = Foo7474.Foo Foo7473.foo

    let tryGetFoo (foo: Foo7474) : Foo7473 option =
        match foo with
        | Foo7474.Foo foo -> Some foo
        | Foo7474.Bar -> None
