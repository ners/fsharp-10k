namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo661 =
    | Foo of Foo660
    | Bar

[<RequireQualifiedAccess>]
module Foo661 =
    let foo: Foo661 = Foo661.Foo Foo660.foo

    let tryGetFoo (foo: Foo661) : Foo660 option =
        match foo with
        | Foo661.Foo foo -> Some foo
        | Foo661.Bar -> None
