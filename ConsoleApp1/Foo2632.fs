namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2632 =
    | Foo of Foo2631
    | Bar

[<RequireQualifiedAccess>]
module Foo2632 =
    let foo: Foo2632 = Foo2632.Foo Foo2631.foo

    let tryGetFoo (foo: Foo2632) : Foo2631 option =
        match foo with
        | Foo2632.Foo foo -> Some foo
        | Foo2632.Bar -> None
