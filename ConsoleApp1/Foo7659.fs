namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7659 =
    | Foo of Foo7658
    | Bar

[<RequireQualifiedAccess>]
module Foo7659 =
    let foo: Foo7659 = Foo7659.Foo Foo7658.foo

    let tryGetFoo (foo: Foo7659) : Foo7658 option =
        match foo with
        | Foo7659.Foo foo -> Some foo
        | Foo7659.Bar -> None
