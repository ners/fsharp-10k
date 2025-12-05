namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7448 =
    | Foo of Foo7447
    | Bar

[<RequireQualifiedAccess>]
module Foo7448 =
    let foo: Foo7448 = Foo7448.Foo Foo7447.foo

    let tryGetFoo (foo: Foo7448) : Foo7447 option =
        match foo with
        | Foo7448.Foo foo -> Some foo
        | Foo7448.Bar -> None
