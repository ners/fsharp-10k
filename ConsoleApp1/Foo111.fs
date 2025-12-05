namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo111 =
    | Foo of Foo110
    | Bar

[<RequireQualifiedAccess>]
module Foo111 =
    let foo: Foo111 = Foo111.Foo Foo110.foo

    let tryGetFoo (foo: Foo111) : Foo110 option =
        match foo with
        | Foo111.Foo foo -> Some foo
        | Foo111.Bar -> None
