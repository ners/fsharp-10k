namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7625 =
    | Foo of Foo7624
    | Bar

[<RequireQualifiedAccess>]
module Foo7625 =
    let foo: Foo7625 = Foo7625.Foo Foo7624.foo

    let tryGetFoo (foo: Foo7625) : Foo7624 option =
        match foo with
        | Foo7625.Foo foo -> Some foo
        | Foo7625.Bar -> None
