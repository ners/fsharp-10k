namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7755 =
    | Foo of Foo7754
    | Bar

[<RequireQualifiedAccess>]
module Foo7755 =
    let foo: Foo7755 = Foo7755.Foo Foo7754.foo

    let tryGetFoo (foo: Foo7755) : Foo7754 option =
        match foo with
        | Foo7755.Foo foo -> Some foo
        | Foo7755.Bar -> None
