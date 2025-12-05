namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3999 =
    | Foo of Foo3998
    | Bar

[<RequireQualifiedAccess>]
module Foo3999 =
    let foo: Foo3999 = Foo3999.Foo Foo3998.foo

    let tryGetFoo (foo: Foo3999) : Foo3998 option =
        match foo with
        | Foo3999.Foo foo -> Some foo
        | Foo3999.Bar -> None
