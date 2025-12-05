namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4432 =
    | Foo of Foo4431
    | Bar

[<RequireQualifiedAccess>]
module Foo4432 =
    let foo: Foo4432 = Foo4432.Foo Foo4431.foo

    let tryGetFoo (foo: Foo4432) : Foo4431 option =
        match foo with
        | Foo4432.Foo foo -> Some foo
        | Foo4432.Bar -> None
