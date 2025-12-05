namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3036 =
    | Foo of Foo3035
    | Bar

[<RequireQualifiedAccess>]
module Foo3036 =
    let foo: Foo3036 = Foo3036.Foo Foo3035.foo

    let tryGetFoo (foo: Foo3036) : Foo3035 option =
        match foo with
        | Foo3036.Foo foo -> Some foo
        | Foo3036.Bar -> None
