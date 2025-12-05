namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3666 =
    | Foo of Foo3665
    | Bar

[<RequireQualifiedAccess>]
module Foo3666 =
    let foo: Foo3666 = Foo3666.Foo Foo3665.foo

    let tryGetFoo (foo: Foo3666) : Foo3665 option =
        match foo with
        | Foo3666.Foo foo -> Some foo
        | Foo3666.Bar -> None
