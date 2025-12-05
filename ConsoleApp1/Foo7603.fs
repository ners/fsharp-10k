namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7603 =
    | Foo of Foo7602
    | Bar

[<RequireQualifiedAccess>]
module Foo7603 =
    let foo: Foo7603 = Foo7603.Foo Foo7602.foo

    let tryGetFoo (foo: Foo7603) : Foo7602 option =
        match foo with
        | Foo7603.Foo foo -> Some foo
        | Foo7603.Bar -> None
