namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3167 =
    | Foo of Foo3166
    | Bar

[<RequireQualifiedAccess>]
module Foo3167 =
    let foo: Foo3167 = Foo3167.Foo Foo3166.foo

    let tryGetFoo (foo: Foo3167) : Foo3166 option =
        match foo with
        | Foo3167.Foo foo -> Some foo
        | Foo3167.Bar -> None
