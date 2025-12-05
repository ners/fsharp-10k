namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7731 =
    | Foo of Foo7730
    | Bar

[<RequireQualifiedAccess>]
module Foo7731 =
    let foo: Foo7731 = Foo7731.Foo Foo7730.foo

    let tryGetFoo (foo: Foo7731) : Foo7730 option =
        match foo with
        | Foo7731.Foo foo -> Some foo
        | Foo7731.Bar -> None
