namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3642 =
    | Foo of Foo3641
    | Bar

[<RequireQualifiedAccess>]
module Foo3642 =
    let foo: Foo3642 = Foo3642.Foo Foo3641.foo

    let tryGetFoo (foo: Foo3642) : Foo3641 option =
        match foo with
        | Foo3642.Foo foo -> Some foo
        | Foo3642.Bar -> None
