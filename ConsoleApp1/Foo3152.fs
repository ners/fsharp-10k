namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3152 =
    | Foo of Foo3151
    | Bar

[<RequireQualifiedAccess>]
module Foo3152 =
    let foo: Foo3152 = Foo3152.Foo Foo3151.foo

    let tryGetFoo (foo: Foo3152) : Foo3151 option =
        match foo with
        | Foo3152.Foo foo -> Some foo
        | Foo3152.Bar -> None
