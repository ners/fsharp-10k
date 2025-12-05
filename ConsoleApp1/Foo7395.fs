namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7395 =
    | Foo of Foo7394
    | Bar

[<RequireQualifiedAccess>]
module Foo7395 =
    let foo: Foo7395 = Foo7395.Foo Foo7394.foo

    let tryGetFoo (foo: Foo7395) : Foo7394 option =
        match foo with
        | Foo7395.Foo foo -> Some foo
        | Foo7395.Bar -> None
