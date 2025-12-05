namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3355 =
    | Foo of Foo3354
    | Bar

[<RequireQualifiedAccess>]
module Foo3355 =
    let foo: Foo3355 = Foo3355.Foo Foo3354.foo

    let tryGetFoo (foo: Foo3355) : Foo3354 option =
        match foo with
        | Foo3355.Foo foo -> Some foo
        | Foo3355.Bar -> None
