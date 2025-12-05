namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7904 =
    | Foo of Foo7903
    | Bar

[<RequireQualifiedAccess>]
module Foo7904 =
    let foo: Foo7904 = Foo7904.Foo Foo7903.foo

    let tryGetFoo (foo: Foo7904) : Foo7903 option =
        match foo with
        | Foo7904.Foo foo -> Some foo
        | Foo7904.Bar -> None
