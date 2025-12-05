namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo244 =
    | Foo of Foo243
    | Bar

[<RequireQualifiedAccess>]
module Foo244 =
    let foo: Foo244 = Foo244.Foo Foo243.foo

    let tryGetFoo (foo: Foo244) : Foo243 option =
        match foo with
        | Foo244.Foo foo -> Some foo
        | Foo244.Bar -> None
