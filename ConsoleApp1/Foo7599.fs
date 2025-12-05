namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7599 =
    | Foo of Foo7598
    | Bar

[<RequireQualifiedAccess>]
module Foo7599 =
    let foo: Foo7599 = Foo7599.Foo Foo7598.foo

    let tryGetFoo (foo: Foo7599) : Foo7598 option =
        match foo with
        | Foo7599.Foo foo -> Some foo
        | Foo7599.Bar -> None
