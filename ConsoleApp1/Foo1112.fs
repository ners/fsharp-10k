namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1112 =
    | Foo of Foo1111
    | Bar

[<RequireQualifiedAccess>]
module Foo1112 =
    let foo: Foo1112 = Foo1112.Foo Foo1111.foo

    let tryGetFoo (foo: Foo1112) : Foo1111 option =
        match foo with
        | Foo1112.Foo foo -> Some foo
        | Foo1112.Bar -> None
