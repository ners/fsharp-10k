namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7920 =
    | Foo of Foo7919
    | Bar

[<RequireQualifiedAccess>]
module Foo7920 =
    let foo: Foo7920 = Foo7920.Foo Foo7919.foo

    let tryGetFoo (foo: Foo7920) : Foo7919 option =
        match foo with
        | Foo7920.Foo foo -> Some foo
        | Foo7920.Bar -> None
