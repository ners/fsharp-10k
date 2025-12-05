namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7574 =
    | Foo of Foo7573
    | Bar

[<RequireQualifiedAccess>]
module Foo7574 =
    let foo: Foo7574 = Foo7574.Foo Foo7573.foo

    let tryGetFoo (foo: Foo7574) : Foo7573 option =
        match foo with
        | Foo7574.Foo foo -> Some foo
        | Foo7574.Bar -> None
