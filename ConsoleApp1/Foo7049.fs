namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7049 =
    | Foo of Foo7048
    | Bar

[<RequireQualifiedAccess>]
module Foo7049 =
    let foo: Foo7049 = Foo7049.Foo Foo7048.foo

    let tryGetFoo (foo: Foo7049) : Foo7048 option =
        match foo with
        | Foo7049.Foo foo -> Some foo
        | Foo7049.Bar -> None
