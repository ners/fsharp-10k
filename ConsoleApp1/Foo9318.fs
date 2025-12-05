namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9318 =
    | Foo of Foo9317
    | Bar

[<RequireQualifiedAccess>]
module Foo9318 =
    let foo: Foo9318 = Foo9318.Foo Foo9317.foo

    let tryGetFoo (foo: Foo9318) : Foo9317 option =
        match foo with
        | Foo9318.Foo foo -> Some foo
        | Foo9318.Bar -> None
