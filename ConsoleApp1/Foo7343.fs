namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7343 =
    | Foo of Foo7342
    | Bar

[<RequireQualifiedAccess>]
module Foo7343 =
    let foo: Foo7343 = Foo7343.Foo Foo7342.foo

    let tryGetFoo (foo: Foo7343) : Foo7342 option =
        match foo with
        | Foo7343.Foo foo -> Some foo
        | Foo7343.Bar -> None
