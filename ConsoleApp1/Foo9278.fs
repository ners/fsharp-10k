namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9278 =
    | Foo of Foo9277
    | Bar

[<RequireQualifiedAccess>]
module Foo9278 =
    let foo: Foo9278 = Foo9278.Foo Foo9277.foo

    let tryGetFoo (foo: Foo9278) : Foo9277 option =
        match foo with
        | Foo9278.Foo foo -> Some foo
        | Foo9278.Bar -> None
