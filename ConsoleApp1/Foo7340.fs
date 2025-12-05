namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7340 =
    | Foo of Foo7339
    | Bar

[<RequireQualifiedAccess>]
module Foo7340 =
    let foo: Foo7340 = Foo7340.Foo Foo7339.foo

    let tryGetFoo (foo: Foo7340) : Foo7339 option =
        match foo with
        | Foo7340.Foo foo -> Some foo
        | Foo7340.Bar -> None
