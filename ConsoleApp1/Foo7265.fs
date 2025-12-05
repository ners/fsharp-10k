namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7265 =
    | Foo of Foo7264
    | Bar

[<RequireQualifiedAccess>]
module Foo7265 =
    let foo: Foo7265 = Foo7265.Foo Foo7264.foo

    let tryGetFoo (foo: Foo7265) : Foo7264 option =
        match foo with
        | Foo7265.Foo foo -> Some foo
        | Foo7265.Bar -> None
