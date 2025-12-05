namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7691 =
    | Foo of Foo7690
    | Bar

[<RequireQualifiedAccess>]
module Foo7691 =
    let foo: Foo7691 = Foo7691.Foo Foo7690.foo

    let tryGetFoo (foo: Foo7691) : Foo7690 option =
        match foo with
        | Foo7691.Foo foo -> Some foo
        | Foo7691.Bar -> None
