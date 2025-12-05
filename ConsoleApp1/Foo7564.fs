namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7564 =
    | Foo of Foo7563
    | Bar

[<RequireQualifiedAccess>]
module Foo7564 =
    let foo: Foo7564 = Foo7564.Foo Foo7563.foo

    let tryGetFoo (foo: Foo7564) : Foo7563 option =
        match foo with
        | Foo7564.Foo foo -> Some foo
        | Foo7564.Bar -> None
