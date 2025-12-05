namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7600 =
    | Foo of Foo7599
    | Bar

[<RequireQualifiedAccess>]
module Foo7600 =
    let foo: Foo7600 = Foo7600.Foo Foo7599.foo

    let tryGetFoo (foo: Foo7600) : Foo7599 option =
        match foo with
        | Foo7600.Foo foo -> Some foo
        | Foo7600.Bar -> None
