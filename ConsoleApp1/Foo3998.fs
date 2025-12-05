namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3998 =
    | Foo of Foo3997
    | Bar

[<RequireQualifiedAccess>]
module Foo3998 =
    let foo: Foo3998 = Foo3998.Foo Foo3997.foo

    let tryGetFoo (foo: Foo3998) : Foo3997 option =
        match foo with
        | Foo3998.Foo foo -> Some foo
        | Foo3998.Bar -> None
