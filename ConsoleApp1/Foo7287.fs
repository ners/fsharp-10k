namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7287 =
    | Foo of Foo7286
    | Bar

[<RequireQualifiedAccess>]
module Foo7287 =
    let foo: Foo7287 = Foo7287.Foo Foo7286.foo

    let tryGetFoo (foo: Foo7287) : Foo7286 option =
        match foo with
        | Foo7287.Foo foo -> Some foo
        | Foo7287.Bar -> None
