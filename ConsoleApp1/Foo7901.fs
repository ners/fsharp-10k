namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7901 =
    | Foo of Foo7900
    | Bar

[<RequireQualifiedAccess>]
module Foo7901 =
    let foo: Foo7901 = Foo7901.Foo Foo7900.foo

    let tryGetFoo (foo: Foo7901) : Foo7900 option =
        match foo with
        | Foo7901.Foo foo -> Some foo
        | Foo7901.Bar -> None
