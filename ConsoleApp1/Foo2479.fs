namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2479 =
    | Foo of Foo2478
    | Bar

[<RequireQualifiedAccess>]
module Foo2479 =
    let foo: Foo2479 = Foo2479.Foo Foo2478.foo

    let tryGetFoo (foo: Foo2479) : Foo2478 option =
        match foo with
        | Foo2479.Foo foo -> Some foo
        | Foo2479.Bar -> None
