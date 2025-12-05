namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7408 =
    | Foo of Foo7407
    | Bar

[<RequireQualifiedAccess>]
module Foo7408 =
    let foo: Foo7408 = Foo7408.Foo Foo7407.foo

    let tryGetFoo (foo: Foo7408) : Foo7407 option =
        match foo with
        | Foo7408.Foo foo -> Some foo
        | Foo7408.Bar -> None
