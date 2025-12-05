namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1111 =
    | Foo of Foo1110
    | Bar

[<RequireQualifiedAccess>]
module Foo1111 =
    let foo: Foo1111 = Foo1111.Foo Foo1110.foo

    let tryGetFoo (foo: Foo1111) : Foo1110 option =
        match foo with
        | Foo1111.Foo foo -> Some foo
        | Foo1111.Bar -> None
