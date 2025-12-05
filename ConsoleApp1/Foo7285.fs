namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7285 =
    | Foo of Foo7284
    | Bar

[<RequireQualifiedAccess>]
module Foo7285 =
    let foo: Foo7285 = Foo7285.Foo Foo7284.foo

    let tryGetFoo (foo: Foo7285) : Foo7284 option =
        match foo with
        | Foo7285.Foo foo -> Some foo
        | Foo7285.Bar -> None
