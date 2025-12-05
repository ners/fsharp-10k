namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7724 =
    | Foo of Foo7723
    | Bar

[<RequireQualifiedAccess>]
module Foo7724 =
    let foo: Foo7724 = Foo7724.Foo Foo7723.foo

    let tryGetFoo (foo: Foo7724) : Foo7723 option =
        match foo with
        | Foo7724.Foo foo -> Some foo
        | Foo7724.Bar -> None
