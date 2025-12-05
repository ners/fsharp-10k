namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3213 =
    | Foo of Foo3212
    | Bar

[<RequireQualifiedAccess>]
module Foo3213 =
    let foo: Foo3213 = Foo3213.Foo Foo3212.foo

    let tryGetFoo (foo: Foo3213) : Foo3212 option =
        match foo with
        | Foo3213.Foo foo -> Some foo
        | Foo3213.Bar -> None
