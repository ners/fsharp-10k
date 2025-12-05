namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3393 =
    | Foo of Foo3392
    | Bar

[<RequireQualifiedAccess>]
module Foo3393 =
    let foo: Foo3393 = Foo3393.Foo Foo3392.foo

    let tryGetFoo (foo: Foo3393) : Foo3392 option =
        match foo with
        | Foo3393.Foo foo -> Some foo
        | Foo3393.Bar -> None
