namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1745 =
    | Foo of Foo1744
    | Bar

[<RequireQualifiedAccess>]
module Foo1745 =
    let foo: Foo1745 = Foo1745.Foo Foo1744.foo

    let tryGetFoo (foo: Foo1745) : Foo1744 option =
        match foo with
        | Foo1745.Foo foo -> Some foo
        | Foo1745.Bar -> None
