namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7605 =
    | Foo of Foo7604
    | Bar

[<RequireQualifiedAccess>]
module Foo7605 =
    let foo: Foo7605 = Foo7605.Foo Foo7604.foo

    let tryGetFoo (foo: Foo7605) : Foo7604 option =
        match foo with
        | Foo7605.Foo foo -> Some foo
        | Foo7605.Bar -> None
