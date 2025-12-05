namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8223 =
    | Foo of Foo8222
    | Bar

[<RequireQualifiedAccess>]
module Foo8223 =
    let foo: Foo8223 = Foo8223.Foo Foo8222.foo

    let tryGetFoo (foo: Foo8223) : Foo8222 option =
        match foo with
        | Foo8223.Foo foo -> Some foo
        | Foo8223.Bar -> None
