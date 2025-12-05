namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7 =
    | Foo of Foo6
    | Bar

[<RequireQualifiedAccess>]
module Foo7 =
    let foo: Foo7 = Foo7.Foo Foo6.foo

    let tryGetFoo (foo: Foo7) : Foo6 option =
        match foo with
        | Foo7.Foo foo -> Some foo
        | Foo7.Bar -> None
