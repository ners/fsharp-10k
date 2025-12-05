namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1904 =
    | Foo of Foo1903
    | Bar

[<RequireQualifiedAccess>]
module Foo1904 =
    let foo: Foo1904 = Foo1904.Foo Foo1903.foo

    let tryGetFoo (foo: Foo1904) : Foo1903 option =
        match foo with
        | Foo1904.Foo foo -> Some foo
        | Foo1904.Bar -> None
