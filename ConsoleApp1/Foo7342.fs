namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7342 =
    | Foo of Foo7341
    | Bar

[<RequireQualifiedAccess>]
module Foo7342 =
    let foo: Foo7342 = Foo7342.Foo Foo7341.foo

    let tryGetFoo (foo: Foo7342) : Foo7341 option =
        match foo with
        | Foo7342.Foo foo -> Some foo
        | Foo7342.Bar -> None
