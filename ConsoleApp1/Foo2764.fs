namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2764 =
    | Foo of Foo2763
    | Bar

[<RequireQualifiedAccess>]
module Foo2764 =
    let foo: Foo2764 = Foo2764.Foo Foo2763.foo

    let tryGetFoo (foo: Foo2764) : Foo2763 option =
        match foo with
        | Foo2764.Foo foo -> Some foo
        | Foo2764.Bar -> None
