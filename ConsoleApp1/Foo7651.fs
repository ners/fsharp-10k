namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7651 =
    | Foo of Foo7650
    | Bar

[<RequireQualifiedAccess>]
module Foo7651 =
    let foo: Foo7651 = Foo7651.Foo Foo7650.foo

    let tryGetFoo (foo: Foo7651) : Foo7650 option =
        match foo with
        | Foo7651.Foo foo -> Some foo
        | Foo7651.Bar -> None
