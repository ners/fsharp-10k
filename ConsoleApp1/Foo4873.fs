namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4873 =
    | Foo of Foo4872
    | Bar

[<RequireQualifiedAccess>]
module Foo4873 =
    let foo: Foo4873 = Foo4873.Foo Foo4872.foo

    let tryGetFoo (foo: Foo4873) : Foo4872 option =
        match foo with
        | Foo4873.Foo foo -> Some foo
        | Foo4873.Bar -> None
