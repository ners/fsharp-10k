namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1781 =
    | Foo of Foo1780
    | Bar

[<RequireQualifiedAccess>]
module Foo1781 =
    let foo: Foo1781 = Foo1781.Foo Foo1780.foo

    let tryGetFoo (foo: Foo1781) : Foo1780 option =
        match foo with
        | Foo1781.Foo foo -> Some foo
        | Foo1781.Bar -> None
