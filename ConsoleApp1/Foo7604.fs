namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7604 =
    | Foo of Foo7603
    | Bar

[<RequireQualifiedAccess>]
module Foo7604 =
    let foo: Foo7604 = Foo7604.Foo Foo7603.foo

    let tryGetFoo (foo: Foo7604) : Foo7603 option =
        match foo with
        | Foo7604.Foo foo -> Some foo
        | Foo7604.Bar -> None
