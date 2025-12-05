namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7113 =
    | Foo of Foo7112
    | Bar

[<RequireQualifiedAccess>]
module Foo7113 =
    let foo: Foo7113 = Foo7113.Foo Foo7112.foo

    let tryGetFoo (foo: Foo7113) : Foo7112 option =
        match foo with
        | Foo7113.Foo foo -> Some foo
        | Foo7113.Bar -> None
