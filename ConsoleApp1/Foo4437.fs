namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4437 =
    | Foo of Foo4436
    | Bar

[<RequireQualifiedAccess>]
module Foo4437 =
    let foo: Foo4437 = Foo4437.Foo Foo4436.foo

    let tryGetFoo (foo: Foo4437) : Foo4436 option =
        match foo with
        | Foo4437.Foo foo -> Some foo
        | Foo4437.Bar -> None
