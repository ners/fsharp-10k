namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7711 =
    | Foo of Foo7710
    | Bar

[<RequireQualifiedAccess>]
module Foo7711 =
    let foo: Foo7711 = Foo7711.Foo Foo7710.foo

    let tryGetFoo (foo: Foo7711) : Foo7710 option =
        match foo with
        | Foo7711.Foo foo -> Some foo
        | Foo7711.Bar -> None
