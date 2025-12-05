namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1394 =
    | Foo of Foo1393
    | Bar

[<RequireQualifiedAccess>]
module Foo1394 =
    let foo: Foo1394 = Foo1394.Foo Foo1393.foo

    let tryGetFoo (foo: Foo1394) : Foo1393 option =
        match foo with
        | Foo1394.Foo foo -> Some foo
        | Foo1394.Bar -> None
