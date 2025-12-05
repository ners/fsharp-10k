namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2160 =
    | Foo of Foo2159
    | Bar

[<RequireQualifiedAccess>]
module Foo2160 =
    let foo: Foo2160 = Foo2160.Foo Foo2159.foo

    let tryGetFoo (foo: Foo2160) : Foo2159 option =
        match foo with
        | Foo2160.Foo foo -> Some foo
        | Foo2160.Bar -> None
