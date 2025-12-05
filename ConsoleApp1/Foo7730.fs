namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7730 =
    | Foo of Foo7729
    | Bar

[<RequireQualifiedAccess>]
module Foo7730 =
    let foo: Foo7730 = Foo7730.Foo Foo7729.foo

    let tryGetFoo (foo: Foo7730) : Foo7729 option =
        match foo with
        | Foo7730.Foo foo -> Some foo
        | Foo7730.Bar -> None
