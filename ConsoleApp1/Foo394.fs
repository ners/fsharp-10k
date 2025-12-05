namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo394 =
    | Foo of Foo393
    | Bar

[<RequireQualifiedAccess>]
module Foo394 =
    let foo: Foo394 = Foo394.Foo Foo393.foo

    let tryGetFoo (foo: Foo394) : Foo393 option =
        match foo with
        | Foo394.Foo foo -> Some foo
        | Foo394.Bar -> None
