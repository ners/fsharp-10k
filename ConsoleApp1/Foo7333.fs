namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7333 =
    | Foo of Foo7332
    | Bar

[<RequireQualifiedAccess>]
module Foo7333 =
    let foo: Foo7333 = Foo7333.Foo Foo7332.foo

    let tryGetFoo (foo: Foo7333) : Foo7332 option =
        match foo with
        | Foo7333.Foo foo -> Some foo
        | Foo7333.Bar -> None
