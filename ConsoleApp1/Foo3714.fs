namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3714 =
    | Foo of Foo3713
    | Bar

[<RequireQualifiedAccess>]
module Foo3714 =
    let foo: Foo3714 = Foo3714.Foo Foo3713.foo

    let tryGetFoo (foo: Foo3714) : Foo3713 option =
        match foo with
        | Foo3714.Foo foo -> Some foo
        | Foo3714.Bar -> None
