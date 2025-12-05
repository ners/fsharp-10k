namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3669 =
    | Foo of Foo3668
    | Bar

[<RequireQualifiedAccess>]
module Foo3669 =
    let foo: Foo3669 = Foo3669.Foo Foo3668.foo

    let tryGetFoo (foo: Foo3669) : Foo3668 option =
        match foo with
        | Foo3669.Foo foo -> Some foo
        | Foo3669.Bar -> None
