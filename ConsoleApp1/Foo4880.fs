namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4880 =
    | Foo of Foo4879
    | Bar

[<RequireQualifiedAccess>]
module Foo4880 =
    let foo: Foo4880 = Foo4880.Foo Foo4879.foo

    let tryGetFoo (foo: Foo4880) : Foo4879 option =
        match foo with
        | Foo4880.Foo foo -> Some foo
        | Foo4880.Bar -> None
