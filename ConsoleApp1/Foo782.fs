namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo782 =
    | Foo of Foo781
    | Bar

[<RequireQualifiedAccess>]
module Foo782 =
    let foo: Foo782 = Foo782.Foo Foo781.foo

    let tryGetFoo (foo: Foo782) : Foo781 option =
        match foo with
        | Foo782.Foo foo -> Some foo
        | Foo782.Bar -> None
