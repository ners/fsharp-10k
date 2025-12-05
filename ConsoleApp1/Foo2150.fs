namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2150 =
    | Foo of Foo2149
    | Bar

[<RequireQualifiedAccess>]
module Foo2150 =
    let foo: Foo2150 = Foo2150.Foo Foo2149.foo

    let tryGetFoo (foo: Foo2150) : Foo2149 option =
        match foo with
        | Foo2150.Foo foo -> Some foo
        | Foo2150.Bar -> None
