namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3577 =
    | Foo of Foo3576
    | Bar

[<RequireQualifiedAccess>]
module Foo3577 =
    let foo: Foo3577 = Foo3577.Foo Foo3576.foo

    let tryGetFoo (foo: Foo3577) : Foo3576 option =
        match foo with
        | Foo3577.Foo foo -> Some foo
        | Foo3577.Bar -> None
