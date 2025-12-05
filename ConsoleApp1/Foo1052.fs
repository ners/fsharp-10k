namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1052 =
    | Foo of Foo1051
    | Bar

[<RequireQualifiedAccess>]
module Foo1052 =
    let foo: Foo1052 = Foo1052.Foo Foo1051.foo

    let tryGetFoo (foo: Foo1052) : Foo1051 option =
        match foo with
        | Foo1052.Foo foo -> Some foo
        | Foo1052.Bar -> None
