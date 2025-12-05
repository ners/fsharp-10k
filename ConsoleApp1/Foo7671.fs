namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7671 =
    | Foo of Foo7670
    | Bar

[<RequireQualifiedAccess>]
module Foo7671 =
    let foo: Foo7671 = Foo7671.Foo Foo7670.foo

    let tryGetFoo (foo: Foo7671) : Foo7670 option =
        match foo with
        | Foo7671.Foo foo -> Some foo
        | Foo7671.Bar -> None
