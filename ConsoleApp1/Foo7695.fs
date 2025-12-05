namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7695 =
    | Foo of Foo7694
    | Bar

[<RequireQualifiedAccess>]
module Foo7695 =
    let foo: Foo7695 = Foo7695.Foo Foo7694.foo

    let tryGetFoo (foo: Foo7695) : Foo7694 option =
        match foo with
        | Foo7695.Foo foo -> Some foo
        | Foo7695.Bar -> None
