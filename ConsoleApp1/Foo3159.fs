namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3159 =
    | Foo of Foo3158
    | Bar

[<RequireQualifiedAccess>]
module Foo3159 =
    let foo: Foo3159 = Foo3159.Foo Foo3158.foo

    let tryGetFoo (foo: Foo3159) : Foo3158 option =
        match foo with
        | Foo3159.Foo foo -> Some foo
        | Foo3159.Bar -> None
