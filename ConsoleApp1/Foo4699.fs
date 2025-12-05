namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4699 =
    | Foo of Foo4698
    | Bar

[<RequireQualifiedAccess>]
module Foo4699 =
    let foo: Foo4699 = Foo4699.Foo Foo4698.foo

    let tryGetFoo (foo: Foo4699) : Foo4698 option =
        match foo with
        | Foo4699.Foo foo -> Some foo
        | Foo4699.Bar -> None
