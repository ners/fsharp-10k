namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1714 =
    | Foo of Foo1713
    | Bar

[<RequireQualifiedAccess>]
module Foo1714 =
    let foo: Foo1714 = Foo1714.Foo Foo1713.foo

    let tryGetFoo (foo: Foo1714) : Foo1713 option =
        match foo with
        | Foo1714.Foo foo -> Some foo
        | Foo1714.Bar -> None
