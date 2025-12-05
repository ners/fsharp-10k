namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7400 =
    | Foo of Foo7399
    | Bar

[<RequireQualifiedAccess>]
module Foo7400 =
    let foo: Foo7400 = Foo7400.Foo Foo7399.foo

    let tryGetFoo (foo: Foo7400) : Foo7399 option =
        match foo with
        | Foo7400.Foo foo -> Some foo
        | Foo7400.Bar -> None
