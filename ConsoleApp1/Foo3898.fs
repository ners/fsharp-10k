namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3898 =
    | Foo of Foo3897
    | Bar

[<RequireQualifiedAccess>]
module Foo3898 =
    let foo: Foo3898 = Foo3898.Foo Foo3897.foo

    let tryGetFoo (foo: Foo3898) : Foo3897 option =
        match foo with
        | Foo3898.Foo foo -> Some foo
        | Foo3898.Bar -> None
