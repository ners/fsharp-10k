namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3043 =
    | Foo of Foo3042
    | Bar

[<RequireQualifiedAccess>]
module Foo3043 =
    let foo: Foo3043 = Foo3043.Foo Foo3042.foo

    let tryGetFoo (foo: Foo3043) : Foo3042 option =
        match foo with
        | Foo3043.Foo foo -> Some foo
        | Foo3043.Bar -> None
