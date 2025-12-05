namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo395 =
    | Foo of Foo394
    | Bar

[<RequireQualifiedAccess>]
module Foo395 =
    let foo: Foo395 = Foo395.Foo Foo394.foo

    let tryGetFoo (foo: Foo395) : Foo394 option =
        match foo with
        | Foo395.Foo foo -> Some foo
        | Foo395.Bar -> None
