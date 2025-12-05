namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7543 =
    | Foo of Foo7542
    | Bar

[<RequireQualifiedAccess>]
module Foo7543 =
    let foo: Foo7543 = Foo7543.Foo Foo7542.foo

    let tryGetFoo (foo: Foo7543) : Foo7542 option =
        match foo with
        | Foo7543.Foo foo -> Some foo
        | Foo7543.Bar -> None
