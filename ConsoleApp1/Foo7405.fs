namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7405 =
    | Foo of Foo7404
    | Bar

[<RequireQualifiedAccess>]
module Foo7405 =
    let foo: Foo7405 = Foo7405.Foo Foo7404.foo

    let tryGetFoo (foo: Foo7405) : Foo7404 option =
        match foo with
        | Foo7405.Foo foo -> Some foo
        | Foo7405.Bar -> None
