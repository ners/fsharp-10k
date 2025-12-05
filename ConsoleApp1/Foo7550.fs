namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7550 =
    | Foo of Foo7549
    | Bar

[<RequireQualifiedAccess>]
module Foo7550 =
    let foo: Foo7550 = Foo7550.Foo Foo7549.foo

    let tryGetFoo (foo: Foo7550) : Foo7549 option =
        match foo with
        | Foo7550.Foo foo -> Some foo
        | Foo7550.Bar -> None
