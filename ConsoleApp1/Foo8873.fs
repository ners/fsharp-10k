namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8873 =
    | Foo of Foo8872
    | Bar

[<RequireQualifiedAccess>]
module Foo8873 =
    let foo: Foo8873 = Foo8873.Foo Foo8872.foo

    let tryGetFoo (foo: Foo8873) : Foo8872 option =
        match foo with
        | Foo8873.Foo foo -> Some foo
        | Foo8873.Bar -> None
