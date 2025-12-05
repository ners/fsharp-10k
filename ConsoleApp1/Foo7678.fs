namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7678 =
    | Foo of Foo7677
    | Bar

[<RequireQualifiedAccess>]
module Foo7678 =
    let foo: Foo7678 = Foo7678.Foo Foo7677.foo

    let tryGetFoo (foo: Foo7678) : Foo7677 option =
        match foo with
        | Foo7678.Foo foo -> Some foo
        | Foo7678.Bar -> None
