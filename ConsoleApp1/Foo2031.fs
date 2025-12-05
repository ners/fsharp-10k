namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2031 =
    | Foo of Foo2030
    | Bar

[<RequireQualifiedAccess>]
module Foo2031 =
    let foo: Foo2031 = Foo2031.Foo Foo2030.foo

    let tryGetFoo (foo: Foo2031) : Foo2030 option =
        match foo with
        | Foo2031.Foo foo -> Some foo
        | Foo2031.Bar -> None
