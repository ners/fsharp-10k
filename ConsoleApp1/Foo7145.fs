namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7145 =
    | Foo of Foo7144
    | Bar

[<RequireQualifiedAccess>]
module Foo7145 =
    let foo: Foo7145 = Foo7145.Foo Foo7144.foo

    let tryGetFoo (foo: Foo7145) : Foo7144 option =
        match foo with
        | Foo7145.Foo foo -> Some foo
        | Foo7145.Bar -> None
