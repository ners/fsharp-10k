namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3192 =
    | Foo of Foo3191
    | Bar

[<RequireQualifiedAccess>]
module Foo3192 =
    let foo: Foo3192 = Foo3192.Foo Foo3191.foo

    let tryGetFoo (foo: Foo3192) : Foo3191 option =
        match foo with
        | Foo3192.Foo foo -> Some foo
        | Foo3192.Bar -> None
