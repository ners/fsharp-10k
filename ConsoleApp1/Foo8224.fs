namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8224 =
    | Foo of Foo8223
    | Bar

[<RequireQualifiedAccess>]
module Foo8224 =
    let foo: Foo8224 = Foo8224.Foo Foo8223.foo

    let tryGetFoo (foo: Foo8224) : Foo8223 option =
        match foo with
        | Foo8224.Foo foo -> Some foo
        | Foo8224.Bar -> None
