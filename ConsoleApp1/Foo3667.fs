namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3667 =
    | Foo of Foo3666
    | Bar

[<RequireQualifiedAccess>]
module Foo3667 =
    let foo: Foo3667 = Foo3667.Foo Foo3666.foo

    let tryGetFoo (foo: Foo3667) : Foo3666 option =
        match foo with
        | Foo3667.Foo foo -> Some foo
        | Foo3667.Bar -> None
