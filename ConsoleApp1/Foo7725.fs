namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7725 =
    | Foo of Foo7724
    | Bar

[<RequireQualifiedAccess>]
module Foo7725 =
    let foo: Foo7725 = Foo7725.Foo Foo7724.foo

    let tryGetFoo (foo: Foo7725) : Foo7724 option =
        match foo with
        | Foo7725.Foo foo -> Some foo
        | Foo7725.Bar -> None
