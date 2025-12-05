namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3291 =
    | Foo of Foo3290
    | Bar

[<RequireQualifiedAccess>]
module Foo3291 =
    let foo: Foo3291 = Foo3291.Foo Foo3290.foo

    let tryGetFoo (foo: Foo3291) : Foo3290 option =
        match foo with
        | Foo3291.Foo foo -> Some foo
        | Foo3291.Bar -> None
