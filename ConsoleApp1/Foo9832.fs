namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9832 =
    | Foo of Foo9831
    | Bar

[<RequireQualifiedAccess>]
module Foo9832 =
    let foo: Foo9832 = Foo9832.Foo Foo9831.foo

    let tryGetFoo (foo: Foo9832) : Foo9831 option =
        match foo with
        | Foo9832.Foo foo -> Some foo
        | Foo9832.Bar -> None
