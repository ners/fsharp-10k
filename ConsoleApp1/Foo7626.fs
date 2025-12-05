namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7626 =
    | Foo of Foo7625
    | Bar

[<RequireQualifiedAccess>]
module Foo7626 =
    let foo: Foo7626 = Foo7626.Foo Foo7625.foo

    let tryGetFoo (foo: Foo7626) : Foo7625 option =
        match foo with
        | Foo7626.Foo foo -> Some foo
        | Foo7626.Bar -> None
