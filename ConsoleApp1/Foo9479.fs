namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9479 =
    | Foo of Foo9478
    | Bar

[<RequireQualifiedAccess>]
module Foo9479 =
    let foo: Foo9479 = Foo9479.Foo Foo9478.foo

    let tryGetFoo (foo: Foo9479) : Foo9478 option =
        match foo with
        | Foo9479.Foo foo -> Some foo
        | Foo9479.Bar -> None
