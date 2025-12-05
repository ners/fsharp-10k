namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7266 =
    | Foo of Foo7265
    | Bar

[<RequireQualifiedAccess>]
module Foo7266 =
    let foo: Foo7266 = Foo7266.Foo Foo7265.foo

    let tryGetFoo (foo: Foo7266) : Foo7265 option =
        match foo with
        | Foo7266.Foo foo -> Some foo
        | Foo7266.Bar -> None
