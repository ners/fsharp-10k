namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7897 =
    | Foo of Foo7896
    | Bar

[<RequireQualifiedAccess>]
module Foo7897 =
    let foo: Foo7897 = Foo7897.Foo Foo7896.foo

    let tryGetFoo (foo: Foo7897) : Foo7896 option =
        match foo with
        | Foo7897.Foo foo -> Some foo
        | Foo7897.Bar -> None
