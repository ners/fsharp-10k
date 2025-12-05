namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7267 =
    | Foo of Foo7266
    | Bar

[<RequireQualifiedAccess>]
module Foo7267 =
    let foo: Foo7267 = Foo7267.Foo Foo7266.foo

    let tryGetFoo (foo: Foo7267) : Foo7266 option =
        match foo with
        | Foo7267.Foo foo -> Some foo
        | Foo7267.Bar -> None
