namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4410 =
    | Foo of Foo4409
    | Bar

[<RequireQualifiedAccess>]
module Foo4410 =
    let foo: Foo4410 = Foo4410.Foo Foo4409.foo

    let tryGetFoo (foo: Foo4410) : Foo4409 option =
        match foo with
        | Foo4410.Foo foo -> Some foo
        | Foo4410.Bar -> None
