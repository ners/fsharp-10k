namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9660 =
    | Foo of Foo9659
    | Bar

[<RequireQualifiedAccess>]
module Foo9660 =
    let foo: Foo9660 = Foo9660.Foo Foo9659.foo

    let tryGetFoo (foo: Foo9660) : Foo9659 option =
        match foo with
        | Foo9660.Foo foo -> Some foo
        | Foo9660.Bar -> None
