namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7919 =
    | Foo of Foo7918
    | Bar

[<RequireQualifiedAccess>]
module Foo7919 =
    let foo: Foo7919 = Foo7919.Foo Foo7918.foo

    let tryGetFoo (foo: Foo7919) : Foo7918 option =
        match foo with
        | Foo7919.Foo foo -> Some foo
        | Foo7919.Bar -> None
