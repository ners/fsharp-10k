namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9264 =
    | Foo of Foo9263
    | Bar

[<RequireQualifiedAccess>]
module Foo9264 =
    let foo: Foo9264 = Foo9264.Foo Foo9263.foo

    let tryGetFoo (foo: Foo9264) : Foo9263 option =
        match foo with
        | Foo9264.Foo foo -> Some foo
        | Foo9264.Bar -> None
