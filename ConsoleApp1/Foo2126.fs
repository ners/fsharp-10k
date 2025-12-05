namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2126 =
    | Foo of Foo2125
    | Bar

[<RequireQualifiedAccess>]
module Foo2126 =
    let foo: Foo2126 = Foo2126.Foo Foo2125.foo

    let tryGetFoo (foo: Foo2126) : Foo2125 option =
        match foo with
        | Foo2126.Foo foo -> Some foo
        | Foo2126.Bar -> None
