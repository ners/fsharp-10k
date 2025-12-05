namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7477 =
    | Foo of Foo7476
    | Bar

[<RequireQualifiedAccess>]
module Foo7477 =
    let foo: Foo7477 = Foo7477.Foo Foo7476.foo

    let tryGetFoo (foo: Foo7477) : Foo7476 option =
        match foo with
        | Foo7477.Foo foo -> Some foo
        | Foo7477.Bar -> None
