namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3000 =
    | Foo of Foo2999
    | Bar

[<RequireQualifiedAccess>]
module Foo3000 =
    let foo: Foo3000 = Foo3000.Foo Foo2999.foo

    let tryGetFoo (foo: Foo3000) : Foo2999 option =
        match foo with
        | Foo3000.Foo foo -> Some foo
        | Foo3000.Bar -> None
