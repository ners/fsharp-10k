namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3665 =
    | Foo of Foo3664
    | Bar

[<RequireQualifiedAccess>]
module Foo3665 =
    let foo: Foo3665 = Foo3665.Foo Foo3664.foo

    let tryGetFoo (foo: Foo3665) : Foo3664 option =
        match foo with
        | Foo3665.Foo foo -> Some foo
        | Foo3665.Bar -> None
