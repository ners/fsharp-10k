namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9999 =
    | Foo of Foo9998
    | Bar

[<RequireQualifiedAccess>]
module Foo9999 =
    let foo: Foo9999 = Foo9999.Foo Foo9998.foo

    let tryGetFoo (foo: Foo9999) : Foo9998 option =
        match foo with
        | Foo9999.Foo foo -> Some foo
        | Foo9999.Bar -> None
