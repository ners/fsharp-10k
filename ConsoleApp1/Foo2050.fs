namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2050 =
    | Foo of Foo2049
    | Bar

[<RequireQualifiedAccess>]
module Foo2050 =
    let foo: Foo2050 = Foo2050.Foo Foo2049.foo

    let tryGetFoo (foo: Foo2050) : Foo2049 option =
        match foo with
        | Foo2050.Foo foo -> Some foo
        | Foo2050.Bar -> None
