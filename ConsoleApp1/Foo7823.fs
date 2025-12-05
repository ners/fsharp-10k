namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7823 =
    | Foo of Foo7822
    | Bar

[<RequireQualifiedAccess>]
module Foo7823 =
    let foo: Foo7823 = Foo7823.Foo Foo7822.foo

    let tryGetFoo (foo: Foo7823) : Foo7822 option =
        match foo with
        | Foo7823.Foo foo -> Some foo
        | Foo7823.Bar -> None
