namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2151 =
    | Foo of Foo2150
    | Bar

[<RequireQualifiedAccess>]
module Foo2151 =
    let foo: Foo2151 = Foo2151.Foo Foo2150.foo

    let tryGetFoo (foo: Foo2151) : Foo2150 option =
        match foo with
        | Foo2151.Foo foo -> Some foo
        | Foo2151.Bar -> None
