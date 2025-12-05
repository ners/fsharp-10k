namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3255 =
    | Foo of Foo3254
    | Bar

[<RequireQualifiedAccess>]
module Foo3255 =
    let foo: Foo3255 = Foo3255.Foo Foo3254.foo

    let tryGetFoo (foo: Foo3255) : Foo3254 option =
        match foo with
        | Foo3255.Foo foo -> Some foo
        | Foo3255.Bar -> None
