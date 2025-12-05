namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9207 =
    | Foo of Foo9206
    | Bar

[<RequireQualifiedAccess>]
module Foo9207 =
    let foo: Foo9207 = Foo9207.Foo Foo9206.foo

    let tryGetFoo (foo: Foo9207) : Foo9206 option =
        match foo with
        | Foo9207.Foo foo -> Some foo
        | Foo9207.Bar -> None
