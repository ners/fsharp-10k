namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7802 =
    | Foo of Foo7801
    | Bar

[<RequireQualifiedAccess>]
module Foo7802 =
    let foo: Foo7802 = Foo7802.Foo Foo7801.foo

    let tryGetFoo (foo: Foo7802) : Foo7801 option =
        match foo with
        | Foo7802.Foo foo -> Some foo
        | Foo7802.Bar -> None
