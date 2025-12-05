namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7494 =
    | Foo of Foo7493
    | Bar

[<RequireQualifiedAccess>]
module Foo7494 =
    let foo: Foo7494 = Foo7494.Foo Foo7493.foo

    let tryGetFoo (foo: Foo7494) : Foo7493 option =
        match foo with
        | Foo7494.Foo foo -> Some foo
        | Foo7494.Bar -> None
