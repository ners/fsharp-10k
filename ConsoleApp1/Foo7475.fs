namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7475 =
    | Foo of Foo7474
    | Bar

[<RequireQualifiedAccess>]
module Foo7475 =
    let foo: Foo7475 = Foo7475.Foo Foo7474.foo

    let tryGetFoo (foo: Foo7475) : Foo7474 option =
        match foo with
        | Foo7475.Foo foo -> Some foo
        | Foo7475.Bar -> None
