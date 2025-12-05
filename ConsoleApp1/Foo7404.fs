namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7404 =
    | Foo of Foo7403
    | Bar

[<RequireQualifiedAccess>]
module Foo7404 =
    let foo: Foo7404 = Foo7404.Foo Foo7403.foo

    let tryGetFoo (foo: Foo7404) : Foo7403 option =
        match foo with
        | Foo7404.Foo foo -> Some foo
        | Foo7404.Bar -> None
