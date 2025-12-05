namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7542 =
    | Foo of Foo7541
    | Bar

[<RequireQualifiedAccess>]
module Foo7542 =
    let foo: Foo7542 = Foo7542.Foo Foo7541.foo

    let tryGetFoo (foo: Foo7542) : Foo7541 option =
        match foo with
        | Foo7542.Foo foo -> Some foo
        | Foo7542.Bar -> None
