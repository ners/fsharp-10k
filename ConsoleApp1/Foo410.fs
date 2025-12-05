namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo410 =
    | Foo of Foo409
    | Bar

[<RequireQualifiedAccess>]
module Foo410 =
    let foo: Foo410 = Foo410.Foo Foo409.foo

    let tryGetFoo (foo: Foo410) : Foo409 option =
        match foo with
        | Foo410.Foo foo -> Some foo
        | Foo410.Bar -> None
