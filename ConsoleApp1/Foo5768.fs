namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5768 =
    | Foo of Foo5767
    | Bar

[<RequireQualifiedAccess>]
module Foo5768 =
    let foo: Foo5768 = Foo5768.Foo Foo5767.foo

    let tryGetFoo (foo: Foo5768) : Foo5767 option =
        match foo with
        | Foo5768.Foo foo -> Some foo
        | Foo5768.Bar -> None
