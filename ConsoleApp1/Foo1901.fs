namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1901 =
    | Foo of Foo1900
    | Bar

[<RequireQualifiedAccess>]
module Foo1901 =
    let foo: Foo1901 = Foo1901.Foo Foo1900.foo

    let tryGetFoo (foo: Foo1901) : Foo1900 option =
        match foo with
        | Foo1901.Foo foo -> Some foo
        | Foo1901.Bar -> None
