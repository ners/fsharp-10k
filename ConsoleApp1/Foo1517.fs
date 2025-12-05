namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1517 =
    | Foo of Foo1516
    | Bar

[<RequireQualifiedAccess>]
module Foo1517 =
    let foo: Foo1517 = Foo1517.Foo Foo1516.foo

    let tryGetFoo (foo: Foo1517) : Foo1516 option =
        match foo with
        | Foo1517.Foo foo -> Some foo
        | Foo1517.Bar -> None
