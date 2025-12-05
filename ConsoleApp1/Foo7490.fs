namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7490 =
    | Foo of Foo7489
    | Bar

[<RequireQualifiedAccess>]
module Foo7490 =
    let foo: Foo7490 = Foo7490.Foo Foo7489.foo

    let tryGetFoo (foo: Foo7490) : Foo7489 option =
        match foo with
        | Foo7490.Foo foo -> Some foo
        | Foo7490.Bar -> None
