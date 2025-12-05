namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3576 =
    | Foo of Foo3575
    | Bar

[<RequireQualifiedAccess>]
module Foo3576 =
    let foo: Foo3576 = Foo3576.Foo Foo3575.foo

    let tryGetFoo (foo: Foo3576) : Foo3575 option =
        match foo with
        | Foo3576.Foo foo -> Some foo
        | Foo3576.Bar -> None
