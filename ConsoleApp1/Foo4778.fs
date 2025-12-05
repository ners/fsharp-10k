namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4778 =
    | Foo of Foo4777
    | Bar

[<RequireQualifiedAccess>]
module Foo4778 =
    let foo: Foo4778 = Foo4778.Foo Foo4777.foo

    let tryGetFoo (foo: Foo4778) : Foo4777 option =
        match foo with
        | Foo4778.Foo foo -> Some foo
        | Foo4778.Bar -> None
