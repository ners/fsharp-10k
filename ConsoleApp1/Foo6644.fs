namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6644 =
    | Foo of Foo6643
    | Bar

[<RequireQualifiedAccess>]
module Foo6644 =
    let foo: Foo6644 = Foo6644.Foo Foo6643.foo

    let tryGetFoo (foo: Foo6644) : Foo6643 option =
        match foo with
        | Foo6644.Foo foo -> Some foo
        | Foo6644.Bar -> None
