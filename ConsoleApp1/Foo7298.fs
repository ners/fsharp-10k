namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7298 =
    | Foo of Foo7297
    | Bar

[<RequireQualifiedAccess>]
module Foo7298 =
    let foo: Foo7298 = Foo7298.Foo Foo7297.foo

    let tryGetFoo (foo: Foo7298) : Foo7297 option =
        match foo with
        | Foo7298.Foo foo -> Some foo
        | Foo7298.Bar -> None
