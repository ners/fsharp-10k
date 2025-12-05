namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7561 =
    | Foo of Foo7560
    | Bar

[<RequireQualifiedAccess>]
module Foo7561 =
    let foo: Foo7561 = Foo7561.Foo Foo7560.foo

    let tryGetFoo (foo: Foo7561) : Foo7560 option =
        match foo with
        | Foo7561.Foo foo -> Some foo
        | Foo7561.Bar -> None
