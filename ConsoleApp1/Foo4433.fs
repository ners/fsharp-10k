namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4433 =
    | Foo of Foo4432
    | Bar

[<RequireQualifiedAccess>]
module Foo4433 =
    let foo: Foo4433 = Foo4433.Foo Foo4432.foo

    let tryGetFoo (foo: Foo4433) : Foo4432 option =
        match foo with
        | Foo4433.Foo foo -> Some foo
        | Foo4433.Bar -> None
