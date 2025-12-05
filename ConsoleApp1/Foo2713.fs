namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2713 =
    | Foo of Foo2712
    | Bar

[<RequireQualifiedAccess>]
module Foo2713 =
    let foo: Foo2713 = Foo2713.Foo Foo2712.foo

    let tryGetFoo (foo: Foo2713) : Foo2712 option =
        match foo with
        | Foo2713.Foo foo -> Some foo
        | Foo2713.Bar -> None
