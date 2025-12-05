namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7341 =
    | Foo of Foo7340
    | Bar

[<RequireQualifiedAccess>]
module Foo7341 =
    let foo: Foo7341 = Foo7341.Foo Foo7340.foo

    let tryGetFoo (foo: Foo7341) : Foo7340 option =
        match foo with
        | Foo7341.Foo foo -> Some foo
        | Foo7341.Bar -> None
