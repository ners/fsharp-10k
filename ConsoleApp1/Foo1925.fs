namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1925 =
    | Foo of Foo1924
    | Bar

[<RequireQualifiedAccess>]
module Foo1925 =
    let foo: Foo1925 = Foo1925.Foo Foo1924.foo

    let tryGetFoo (foo: Foo1925) : Foo1924 option =
        match foo with
        | Foo1925.Foo foo -> Some foo
        | Foo1925.Bar -> None
