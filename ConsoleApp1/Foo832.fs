namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo832 =
    | Foo of Foo831
    | Bar

[<RequireQualifiedAccess>]
module Foo832 =
    let foo: Foo832 = Foo832.Foo Foo831.foo

    let tryGetFoo (foo: Foo832) : Foo831 option =
        match foo with
        | Foo832.Foo foo -> Some foo
        | Foo832.Bar -> None
