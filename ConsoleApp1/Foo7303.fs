namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7303 =
    | Foo of Foo7302
    | Bar

[<RequireQualifiedAccess>]
module Foo7303 =
    let foo: Foo7303 = Foo7303.Foo Foo7302.foo

    let tryGetFoo (foo: Foo7303) : Foo7302 option =
        match foo with
        | Foo7303.Foo foo -> Some foo
        | Foo7303.Bar -> None
