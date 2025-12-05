namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3668 =
    | Foo of Foo3667
    | Bar

[<RequireQualifiedAccess>]
module Foo3668 =
    let foo: Foo3668 = Foo3668.Foo Foo3667.foo

    let tryGetFoo (foo: Foo3668) : Foo3667 option =
        match foo with
        | Foo3668.Foo foo -> Some foo
        | Foo3668.Bar -> None
