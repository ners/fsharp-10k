namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7425 =
    | Foo of Foo7424
    | Bar

[<RequireQualifiedAccess>]
module Foo7425 =
    let foo: Foo7425 = Foo7425.Foo Foo7424.foo

    let tryGetFoo (foo: Foo7425) : Foo7424 option =
        match foo with
        | Foo7425.Foo foo -> Some foo
        | Foo7425.Bar -> None
