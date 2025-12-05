namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7980 =
    | Foo of Foo7979
    | Bar

[<RequireQualifiedAccess>]
module Foo7980 =
    let foo: Foo7980 = Foo7980.Foo Foo7979.foo

    let tryGetFoo (foo: Foo7980) : Foo7979 option =
        match foo with
        | Foo7980.Foo foo -> Some foo
        | Foo7980.Bar -> None
