namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7801 =
    | Foo of Foo7800
    | Bar

[<RequireQualifiedAccess>]
module Foo7801 =
    let foo: Foo7801 = Foo7801.Foo Foo7800.foo

    let tryGetFoo (foo: Foo7801) : Foo7800 option =
        match foo with
        | Foo7801.Foo foo -> Some foo
        | Foo7801.Bar -> None
