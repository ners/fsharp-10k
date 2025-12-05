namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo781 =
    | Foo of Foo780
    | Bar

[<RequireQualifiedAccess>]
module Foo781 =
    let foo: Foo781 = Foo781.Foo Foo780.foo

    let tryGetFoo (foo: Foo781) : Foo780 option =
        match foo with
        | Foo781.Foo foo -> Some foo
        | Foo781.Bar -> None
