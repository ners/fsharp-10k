namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7350 =
    | Foo of Foo7349
    | Bar

[<RequireQualifiedAccess>]
module Foo7350 =
    let foo: Foo7350 = Foo7350.Foo Foo7349.foo

    let tryGetFoo (foo: Foo7350) : Foo7349 option =
        match foo with
        | Foo7350.Foo foo -> Some foo
        | Foo7350.Bar -> None
