namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9208 =
    | Foo of Foo9207
    | Bar

[<RequireQualifiedAccess>]
module Foo9208 =
    let foo: Foo9208 = Foo9208.Foo Foo9207.foo

    let tryGetFoo (foo: Foo9208) : Foo9207 option =
        match foo with
        | Foo9208.Foo foo -> Some foo
        | Foo9208.Bar -> None
