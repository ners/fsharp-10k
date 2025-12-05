namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7696 =
    | Foo of Foo7695
    | Bar

[<RequireQualifiedAccess>]
module Foo7696 =
    let foo: Foo7696 = Foo7696.Foo Foo7695.foo

    let tryGetFoo (foo: Foo7696) : Foo7695 option =
        match foo with
        | Foo7696.Foo foo -> Some foo
        | Foo7696.Bar -> None
