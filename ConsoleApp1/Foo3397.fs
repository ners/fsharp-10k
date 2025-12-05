namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3397 =
    | Foo of Foo3396
    | Bar

[<RequireQualifiedAccess>]
module Foo3397 =
    let foo: Foo3397 = Foo3397.Foo Foo3396.foo

    let tryGetFoo (foo: Foo3397) : Foo3396 option =
        match foo with
        | Foo3397.Foo foo -> Some foo
        | Foo3397.Bar -> None
