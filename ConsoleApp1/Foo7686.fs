namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7686 =
    | Foo of Foo7685
    | Bar

[<RequireQualifiedAccess>]
module Foo7686 =
    let foo: Foo7686 = Foo7686.Foo Foo7685.foo

    let tryGetFoo (foo: Foo7686) : Foo7685 option =
        match foo with
        | Foo7686.Foo foo -> Some foo
        | Foo7686.Bar -> None
