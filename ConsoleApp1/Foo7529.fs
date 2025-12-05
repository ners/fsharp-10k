namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7529 =
    | Foo of Foo7528
    | Bar

[<RequireQualifiedAccess>]
module Foo7529 =
    let foo: Foo7529 = Foo7529.Foo Foo7528.foo

    let tryGetFoo (foo: Foo7529) : Foo7528 option =
        match foo with
        | Foo7529.Foo foo -> Some foo
        | Foo7529.Bar -> None
