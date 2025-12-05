namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1761 =
    | Foo of Foo1760
    | Bar

[<RequireQualifiedAccess>]
module Foo1761 =
    let foo: Foo1761 = Foo1761.Foo Foo1760.foo

    let tryGetFoo (foo: Foo1761) : Foo1760 option =
        match foo with
        | Foo1761.Foo foo -> Some foo
        | Foo1761.Bar -> None
