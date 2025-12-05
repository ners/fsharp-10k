namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7253 =
    | Foo of Foo7252
    | Bar

[<RequireQualifiedAccess>]
module Foo7253 =
    let foo: Foo7253 = Foo7253.Foo Foo7252.foo

    let tryGetFoo (foo: Foo7253) : Foo7252 option =
        match foo with
        | Foo7253.Foo foo -> Some foo
        | Foo7253.Bar -> None
