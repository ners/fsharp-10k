namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7252 =
    | Foo of Foo7251
    | Bar

[<RequireQualifiedAccess>]
module Foo7252 =
    let foo: Foo7252 = Foo7252.Foo Foo7251.foo

    let tryGetFoo (foo: Foo7252) : Foo7251 option =
        match foo with
        | Foo7252.Foo foo -> Some foo
        | Foo7252.Bar -> None
