namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3012 =
    | Foo of Foo3011
    | Bar

[<RequireQualifiedAccess>]
module Foo3012 =
    let foo: Foo3012 = Foo3012.Foo Foo3011.foo

    let tryGetFoo (foo: Foo3012) : Foo3011 option =
        match foo with
        | Foo3012.Foo foo -> Some foo
        | Foo3012.Bar -> None
