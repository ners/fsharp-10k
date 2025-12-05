namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4740 =
    | Foo of Foo4739
    | Bar

[<RequireQualifiedAccess>]
module Foo4740 =
    let foo: Foo4740 = Foo4740.Foo Foo4739.foo

    let tryGetFoo (foo: Foo4740) : Foo4739 option =
        match foo with
        | Foo4740.Foo foo -> Some foo
        | Foo4740.Bar -> None
