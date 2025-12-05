namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7785 =
    | Foo of Foo7784
    | Bar

[<RequireQualifiedAccess>]
module Foo7785 =
    let foo: Foo7785 = Foo7785.Foo Foo7784.foo

    let tryGetFoo (foo: Foo7785) : Foo7784 option =
        match foo with
        | Foo7785.Foo foo -> Some foo
        | Foo7785.Bar -> None
