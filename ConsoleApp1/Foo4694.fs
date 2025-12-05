namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4694 =
    | Foo of Foo4693
    | Bar

[<RequireQualifiedAccess>]
module Foo4694 =
    let foo: Foo4694 = Foo4694.Foo Foo4693.foo

    let tryGetFoo (foo: Foo4694) : Foo4693 option =
        match foo with
        | Foo4694.Foo foo -> Some foo
        | Foo4694.Bar -> None
