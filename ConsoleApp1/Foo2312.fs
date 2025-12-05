namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2312 =
    | Foo of Foo2311
    | Bar

[<RequireQualifiedAccess>]
module Foo2312 =
    let foo: Foo2312 = Foo2312.Foo Foo2311.foo

    let tryGetFoo (foo: Foo2312) : Foo2311 option =
        match foo with
        | Foo2312.Foo foo -> Some foo
        | Foo2312.Bar -> None
