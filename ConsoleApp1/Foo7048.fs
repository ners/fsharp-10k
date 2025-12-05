namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7048 =
    | Foo of Foo7047
    | Bar

[<RequireQualifiedAccess>]
module Foo7048 =
    let foo: Foo7048 = Foo7048.Foo Foo7047.foo

    let tryGetFoo (foo: Foo7048) : Foo7047 option =
        match foo with
        | Foo7048.Foo foo -> Some foo
        | Foo7048.Bar -> None
