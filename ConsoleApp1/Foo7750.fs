namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7750 =
    | Foo of Foo7749
    | Bar

[<RequireQualifiedAccess>]
module Foo7750 =
    let foo: Foo7750 = Foo7750.Foo Foo7749.foo

    let tryGetFoo (foo: Foo7750) : Foo7749 option =
        match foo with
        | Foo7750.Foo foo -> Some foo
        | Foo7750.Bar -> None
