namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4334 =
    | Foo of Foo4333
    | Bar

[<RequireQualifiedAccess>]
module Foo4334 =
    let foo: Foo4334 = Foo4334.Foo Foo4333.foo

    let tryGetFoo (foo: Foo4334) : Foo4333 option =
        match foo with
        | Foo4334.Foo foo -> Some foo
        | Foo4334.Bar -> None
