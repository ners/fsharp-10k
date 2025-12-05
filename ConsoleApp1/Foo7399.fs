namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7399 =
    | Foo of Foo7398
    | Bar

[<RequireQualifiedAccess>]
module Foo7399 =
    let foo: Foo7399 = Foo7399.Foo Foo7398.foo

    let tryGetFoo (foo: Foo7399) : Foo7398 option =
        match foo with
        | Foo7399.Foo foo -> Some foo
        | Foo7399.Bar -> None
