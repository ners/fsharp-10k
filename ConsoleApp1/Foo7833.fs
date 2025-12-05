namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7833 =
    | Foo of Foo7832
    | Bar

[<RequireQualifiedAccess>]
module Foo7833 =
    let foo: Foo7833 = Foo7833.Foo Foo7832.foo

    let tryGetFoo (foo: Foo7833) : Foo7832 option =
        match foo with
        | Foo7833.Foo foo -> Some foo
        | Foo7833.Bar -> None
