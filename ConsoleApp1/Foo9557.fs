namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9557 =
    | Foo of Foo9556
    | Bar

[<RequireQualifiedAccess>]
module Foo9557 =
    let foo: Foo9557 = Foo9557.Foo Foo9556.foo

    let tryGetFoo (foo: Foo9557) : Foo9556 option =
        match foo with
        | Foo9557.Foo foo -> Some foo
        | Foo9557.Bar -> None
