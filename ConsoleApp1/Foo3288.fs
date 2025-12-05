namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3288 =
    | Foo of Foo3287
    | Bar

[<RequireQualifiedAccess>]
module Foo3288 =
    let foo: Foo3288 = Foo3288.Foo Foo3287.foo

    let tryGetFoo (foo: Foo3288) : Foo3287 option =
        match foo with
        | Foo3288.Foo foo -> Some foo
        | Foo3288.Bar -> None
