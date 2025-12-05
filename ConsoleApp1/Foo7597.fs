namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7597 =
    | Foo of Foo7596
    | Bar

[<RequireQualifiedAccess>]
module Foo7597 =
    let foo: Foo7597 = Foo7597.Foo Foo7596.foo

    let tryGetFoo (foo: Foo7597) : Foo7596 option =
        match foo with
        | Foo7597.Foo foo -> Some foo
        | Foo7597.Bar -> None
