namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7146 =
    | Foo of Foo7145
    | Bar

[<RequireQualifiedAccess>]
module Foo7146 =
    let foo: Foo7146 = Foo7146.Foo Foo7145.foo

    let tryGetFoo (foo: Foo7146) : Foo7145 option =
        match foo with
        | Foo7146.Foo foo -> Some foo
        | Foo7146.Bar -> None
