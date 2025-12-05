namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3814 =
    | Foo of Foo3813
    | Bar

[<RequireQualifiedAccess>]
module Foo3814 =
    let foo: Foo3814 = Foo3814.Foo Foo3813.foo

    let tryGetFoo (foo: Foo3814) : Foo3813 option =
        match foo with
        | Foo3814.Foo foo -> Some foo
        | Foo3814.Bar -> None
