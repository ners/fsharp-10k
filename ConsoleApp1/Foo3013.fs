namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3013 =
    | Foo of Foo3012
    | Bar

[<RequireQualifiedAccess>]
module Foo3013 =
    let foo: Foo3013 = Foo3013.Foo Foo3012.foo

    let tryGetFoo (foo: Foo3013) : Foo3012 option =
        match foo with
        | Foo3013.Foo foo -> Some foo
        | Foo3013.Bar -> None
