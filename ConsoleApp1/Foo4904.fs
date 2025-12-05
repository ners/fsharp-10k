namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4904 =
    | Foo of Foo4903
    | Bar

[<RequireQualifiedAccess>]
module Foo4904 =
    let foo: Foo4904 = Foo4904.Foo Foo4903.foo

    let tryGetFoo (foo: Foo4904) : Foo4903 option =
        match foo with
        | Foo4904.Foo foo -> Some foo
        | Foo4904.Bar -> None
