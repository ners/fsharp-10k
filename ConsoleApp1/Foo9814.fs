namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9814 =
    | Foo of Foo9813
    | Bar

[<RequireQualifiedAccess>]
module Foo9814 =
    let foo: Foo9814 = Foo9814.Foo Foo9813.foo

    let tryGetFoo (foo: Foo9814) : Foo9813 option =
        match foo with
        | Foo9814.Foo foo -> Some foo
        | Foo9814.Bar -> None
