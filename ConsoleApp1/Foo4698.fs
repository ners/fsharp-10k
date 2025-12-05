namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4698 =
    | Foo of Foo4697
    | Bar

[<RequireQualifiedAccess>]
module Foo4698 =
    let foo: Foo4698 = Foo4698.Foo Foo4697.foo

    let tryGetFoo (foo: Foo4698) : Foo4697 option =
        match foo with
        | Foo4698.Foo foo -> Some foo
        | Foo4698.Bar -> None
