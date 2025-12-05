namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3117 =
    | Foo of Foo3116
    | Bar

[<RequireQualifiedAccess>]
module Foo3117 =
    let foo: Foo3117 = Foo3117.Foo Foo3116.foo

    let tryGetFoo (foo: Foo3117) : Foo3116 option =
        match foo with
        | Foo3117.Foo foo -> Some foo
        | Foo3117.Bar -> None
