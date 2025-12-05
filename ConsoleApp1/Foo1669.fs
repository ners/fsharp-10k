namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1669 =
    | Foo of Foo1668
    | Bar

[<RequireQualifiedAccess>]
module Foo1669 =
    let foo: Foo1669 = Foo1669.Foo Foo1668.foo

    let tryGetFoo (foo: Foo1669) : Foo1668 option =
        match foo with
        | Foo1669.Foo foo -> Some foo
        | Foo1669.Bar -> None
