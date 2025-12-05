namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7294 =
    | Foo of Foo7293
    | Bar

[<RequireQualifiedAccess>]
module Foo7294 =
    let foo: Foo7294 = Foo7294.Foo Foo7293.foo

    let tryGetFoo (foo: Foo7294) : Foo7293 option =
        match foo with
        | Foo7294.Foo foo -> Some foo
        | Foo7294.Bar -> None
