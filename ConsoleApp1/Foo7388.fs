namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7388 =
    | Foo of Foo7387
    | Bar

[<RequireQualifiedAccess>]
module Foo7388 =
    let foo: Foo7388 = Foo7388.Foo Foo7387.foo

    let tryGetFoo (foo: Foo7388) : Foo7387 option =
        match foo with
        | Foo7388.Foo foo -> Some foo
        | Foo7388.Bar -> None
