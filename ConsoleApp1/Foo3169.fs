namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3169 =
    | Foo of Foo3168
    | Bar

[<RequireQualifiedAccess>]
module Foo3169 =
    let foo: Foo3169 = Foo3169.Foo Foo3168.foo

    let tryGetFoo (foo: Foo3169) : Foo3168 option =
        match foo with
        | Foo3169.Foo foo -> Some foo
        | Foo3169.Bar -> None
