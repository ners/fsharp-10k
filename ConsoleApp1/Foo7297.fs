namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7297 =
    | Foo of Foo7296
    | Bar

[<RequireQualifiedAccess>]
module Foo7297 =
    let foo: Foo7297 = Foo7297.Foo Foo7296.foo

    let tryGetFoo (foo: Foo7297) : Foo7296 option =
        match foo with
        | Foo7297.Foo foo -> Some foo
        | Foo7297.Bar -> None
