namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9277 =
    | Foo of Foo9276
    | Bar

[<RequireQualifiedAccess>]
module Foo9277 =
    let foo: Foo9277 = Foo9277.Foo Foo9276.foo

    let tryGetFoo (foo: Foo9277) : Foo9276 option =
        match foo with
        | Foo9277.Foo foo -> Some foo
        | Foo9277.Bar -> None
