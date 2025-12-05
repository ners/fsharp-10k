namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7320 =
    | Foo of Foo7319
    | Bar

[<RequireQualifiedAccess>]
module Foo7320 =
    let foo: Foo7320 = Foo7320.Foo Foo7319.foo

    let tryGetFoo (foo: Foo7320) : Foo7319 option =
        match foo with
        | Foo7320.Foo foo -> Some foo
        | Foo7320.Bar -> None
