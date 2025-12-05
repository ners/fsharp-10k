namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7658 =
    | Foo of Foo7657
    | Bar

[<RequireQualifiedAccess>]
module Foo7658 =
    let foo: Foo7658 = Foo7658.Foo Foo7657.foo

    let tryGetFoo (foo: Foo7658) : Foo7657 option =
        match foo with
        | Foo7658.Foo foo -> Some foo
        | Foo7658.Bar -> None
