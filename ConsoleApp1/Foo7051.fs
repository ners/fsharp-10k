namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7051 =
    | Foo of Foo7050
    | Bar

[<RequireQualifiedAccess>]
module Foo7051 =
    let foo: Foo7051 = Foo7051.Foo Foo7050.foo

    let tryGetFoo (foo: Foo7051) : Foo7050 option =
        match foo with
        | Foo7051.Foo foo -> Some foo
        | Foo7051.Bar -> None
