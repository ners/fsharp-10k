namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9117 =
    | Foo of Foo9116
    | Bar

[<RequireQualifiedAccess>]
module Foo9117 =
    let foo: Foo9117 = Foo9117.Foo Foo9116.foo

    let tryGetFoo (foo: Foo9117) : Foo9116 option =
        match foo with
        | Foo9117.Foo foo -> Some foo
        | Foo9117.Bar -> None
