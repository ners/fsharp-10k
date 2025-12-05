namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7389 =
    | Foo of Foo7388
    | Bar

[<RequireQualifiedAccess>]
module Foo7389 =
    let foo: Foo7389 = Foo7389.Foo Foo7388.foo

    let tryGetFoo (foo: Foo7389) : Foo7388 option =
        match foo with
        | Foo7389.Foo foo -> Some foo
        | Foo7389.Bar -> None
