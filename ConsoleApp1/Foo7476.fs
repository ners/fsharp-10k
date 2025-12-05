namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7476 =
    | Foo of Foo7475
    | Bar

[<RequireQualifiedAccess>]
module Foo7476 =
    let foo: Foo7476 = Foo7476.Foo Foo7475.foo

    let tryGetFoo (foo: Foo7476) : Foo7475 option =
        match foo with
        | Foo7476.Foo foo -> Some foo
        | Foo7476.Bar -> None
