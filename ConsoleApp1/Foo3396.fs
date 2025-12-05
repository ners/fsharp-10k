namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3396 =
    | Foo of Foo3395
    | Bar

[<RequireQualifiedAccess>]
module Foo3396 =
    let foo: Foo3396 = Foo3396.Foo Foo3395.foo

    let tryGetFoo (foo: Foo3396) : Foo3395 option =
        match foo with
        | Foo3396.Foo foo -> Some foo
        | Foo3396.Bar -> None
