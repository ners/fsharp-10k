namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4566 =
    | Foo of Foo4565
    | Bar

[<RequireQualifiedAccess>]
module Foo4566 =
    let foo: Foo4566 = Foo4566.Foo Foo4565.foo

    let tryGetFoo (foo: Foo4566) : Foo4565 option =
        match foo with
        | Foo4566.Foo foo -> Some foo
        | Foo4566.Bar -> None
