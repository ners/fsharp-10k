namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3815 =
    | Foo of Foo3814
    | Bar

[<RequireQualifiedAccess>]
module Foo3815 =
    let foo: Foo3815 = Foo3815.Foo Foo3814.foo

    let tryGetFoo (foo: Foo3815) : Foo3814 option =
        match foo with
        | Foo3815.Foo foo -> Some foo
        | Foo3815.Bar -> None
