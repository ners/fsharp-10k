namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7112 =
    | Foo of Foo7111
    | Bar

[<RequireQualifiedAccess>]
module Foo7112 =
    let foo: Foo7112 = Foo7112.Foo Foo7111.foo

    let tryGetFoo (foo: Foo7112) : Foo7111 option =
        match foo with
        | Foo7112.Foo foo -> Some foo
        | Foo7112.Bar -> None
