namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7563 =
    | Foo of Foo7562
    | Bar

[<RequireQualifiedAccess>]
module Foo7563 =
    let foo: Foo7563 = Foo7563.Foo Foo7562.foo

    let tryGetFoo (foo: Foo7563) : Foo7562 option =
        match foo with
        | Foo7563.Foo foo -> Some foo
        | Foo7563.Bar -> None
