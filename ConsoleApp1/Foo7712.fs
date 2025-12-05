namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7712 =
    | Foo of Foo7711
    | Bar

[<RequireQualifiedAccess>]
module Foo7712 =
    let foo: Foo7712 = Foo7712.Foo Foo7711.foo

    let tryGetFoo (foo: Foo7712) : Foo7711 option =
        match foo with
        | Foo7712.Foo foo -> Some foo
        | Foo7712.Bar -> None
