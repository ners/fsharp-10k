namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo667 =
    | Foo of Foo666
    | Bar

[<RequireQualifiedAccess>]
module Foo667 =
    let foo: Foo667 = Foo667.Foo Foo666.foo

    let tryGetFoo (foo: Foo667) : Foo666 option =
        match foo with
        | Foo667.Foo foo -> Some foo
        | Foo667.Bar -> None
