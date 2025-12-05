namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3773 =
    | Foo of Foo3772
    | Bar

[<RequireQualifiedAccess>]
module Foo3773 =
    let foo: Foo3773 = Foo3773.Foo Foo3772.foo

    let tryGetFoo (foo: Foo3773) : Foo3772 option =
        match foo with
        | Foo3773.Foo foo -> Some foo
        | Foo3773.Bar -> None
