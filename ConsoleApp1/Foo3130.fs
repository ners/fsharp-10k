namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3130 =
    | Foo of Foo3129
    | Bar

[<RequireQualifiedAccess>]
module Foo3130 =
    let foo: Foo3130 = Foo3130.Foo Foo3129.foo

    let tryGetFoo (foo: Foo3130) : Foo3129 option =
        match foo with
        | Foo3130.Foo foo -> Some foo
        | Foo3130.Bar -> None
