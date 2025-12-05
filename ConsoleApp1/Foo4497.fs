namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4497 =
    | Foo of Foo4496
    | Bar

[<RequireQualifiedAccess>]
module Foo4497 =
    let foo: Foo4497 = Foo4497.Foo Foo4496.foo

    let tryGetFoo (foo: Foo4497) : Foo4496 option =
        match foo with
        | Foo4497.Foo foo -> Some foo
        | Foo4497.Bar -> None
