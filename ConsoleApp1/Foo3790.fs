namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3790 =
    | Foo of Foo3789
    | Bar

[<RequireQualifiedAccess>]
module Foo3790 =
    let foo: Foo3790 = Foo3790.Foo Foo3789.foo

    let tryGetFoo (foo: Foo3790) : Foo3789 option =
        match foo with
        | Foo3790.Foo foo -> Some foo
        | Foo3790.Bar -> None
