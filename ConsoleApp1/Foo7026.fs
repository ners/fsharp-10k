namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7026 =
    | Foo of Foo7025
    | Bar

[<RequireQualifiedAccess>]
module Foo7026 =
    let foo: Foo7026 = Foo7026.Foo Foo7025.foo

    let tryGetFoo (foo: Foo7026) : Foo7025 option =
        match foo with
        | Foo7026.Foo foo -> Some foo
        | Foo7026.Bar -> None
