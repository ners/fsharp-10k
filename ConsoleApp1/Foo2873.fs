namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2873 =
    | Foo of Foo2872
    | Bar

[<RequireQualifiedAccess>]
module Foo2873 =
    let foo: Foo2873 = Foo2873.Foo Foo2872.foo

    let tryGetFoo (foo: Foo2873) : Foo2872 option =
        match foo with
        | Foo2873.Foo foo -> Some foo
        | Foo2873.Bar -> None
