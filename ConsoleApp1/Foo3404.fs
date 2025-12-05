namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3404 =
    | Foo of Foo3403
    | Bar

[<RequireQualifiedAccess>]
module Foo3404 =
    let foo: Foo3404 = Foo3404.Foo Foo3403.foo

    let tryGetFoo (foo: Foo3404) : Foo3403 option =
        match foo with
        | Foo3404.Foo foo -> Some foo
        | Foo3404.Bar -> None
