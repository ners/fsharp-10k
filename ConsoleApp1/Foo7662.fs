namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7662 =
    | Foo of Foo7661
    | Bar

[<RequireQualifiedAccess>]
module Foo7662 =
    let foo: Foo7662 = Foo7662.Foo Foo7661.foo

    let tryGetFoo (foo: Foo7662) : Foo7661 option =
        match foo with
        | Foo7662.Foo foo -> Some foo
        | Foo7662.Bar -> None
