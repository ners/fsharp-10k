namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7598 =
    | Foo of Foo7597
    | Bar

[<RequireQualifiedAccess>]
module Foo7598 =
    let foo: Foo7598 = Foo7598.Foo Foo7597.foo

    let tryGetFoo (foo: Foo7598) : Foo7597 option =
        match foo with
        | Foo7598.Foo foo -> Some foo
        | Foo7598.Bar -> None
