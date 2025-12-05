namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo873 =
    | Foo of Foo872
    | Bar

[<RequireQualifiedAccess>]
module Foo873 =
    let foo: Foo873 = Foo873.Foo Foo872.foo

    let tryGetFoo (foo: Foo873) : Foo872 option =
        match foo with
        | Foo873.Foo foo -> Some foo
        | Foo873.Bar -> None
