namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3160 =
    | Foo of Foo3159
    | Bar

[<RequireQualifiedAccess>]
module Foo3160 =
    let foo: Foo3160 = Foo3160.Foo Foo3159.foo

    let tryGetFoo (foo: Foo3160) : Foo3159 option =
        match foo with
        | Foo3160.Foo foo -> Some foo
        | Foo3160.Bar -> None
