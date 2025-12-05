namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9951 =
    | Foo of Foo9950
    | Bar

[<RequireQualifiedAccess>]
module Foo9951 =
    let foo: Foo9951 = Foo9951.Foo Foo9950.foo

    let tryGetFoo (foo: Foo9951) : Foo9950 option =
        match foo with
        | Foo9951.Foo foo -> Some foo
        | Foo9951.Bar -> None
