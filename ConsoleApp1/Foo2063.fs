namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2063 =
    | Foo of Foo2062
    | Bar

[<RequireQualifiedAccess>]
module Foo2063 =
    let foo: Foo2063 = Foo2063.Foo Foo2062.foo

    let tryGetFoo (foo: Foo2063) : Foo2062 option =
        match foo with
        | Foo2063.Foo foo -> Some foo
        | Foo2063.Bar -> None
