namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7446 =
    | Foo of Foo7445
    | Bar

[<RequireQualifiedAccess>]
module Foo7446 =
    let foo: Foo7446 = Foo7446.Foo Foo7445.foo

    let tryGetFoo (foo: Foo7446) : Foo7445 option =
        match foo with
        | Foo7446.Foo foo -> Some foo
        | Foo7446.Bar -> None
