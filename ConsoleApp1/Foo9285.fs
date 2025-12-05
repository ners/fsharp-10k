namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9285 =
    | Foo of Foo9284
    | Bar

[<RequireQualifiedAccess>]
module Foo9285 =
    let foo: Foo9285 = Foo9285.Foo Foo9284.foo

    let tryGetFoo (foo: Foo9285) : Foo9284 option =
        match foo with
        | Foo9285.Foo foo -> Some foo
        | Foo9285.Bar -> None
