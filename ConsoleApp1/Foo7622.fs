namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7622 =
    | Foo of Foo7621
    | Bar

[<RequireQualifiedAccess>]
module Foo7622 =
    let foo: Foo7622 = Foo7622.Foo Foo7621.foo

    let tryGetFoo (foo: Foo7622) : Foo7621 option =
        match foo with
        | Foo7622.Foo foo -> Some foo
        | Foo7622.Bar -> None
