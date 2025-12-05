namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8342 =
    | Foo of Foo8341
    | Bar

[<RequireQualifiedAccess>]
module Foo8342 =
    let foo: Foo8342 = Foo8342.Foo Foo8341.foo

    let tryGetFoo (foo: Foo8342) : Foo8341 option =
        match foo with
        | Foo8342.Foo foo -> Some foo
        | Foo8342.Bar -> None
