namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1902 =
    | Foo of Foo1901
    | Bar

[<RequireQualifiedAccess>]
module Foo1902 =
    let foo: Foo1902 = Foo1902.Foo Foo1901.foo

    let tryGetFoo (foo: Foo1902) : Foo1901 option =
        match foo with
        | Foo1902.Foo foo -> Some foo
        | Foo1902.Bar -> None
