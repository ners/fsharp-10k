namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo558 =
    | Foo of Foo557
    | Bar

[<RequireQualifiedAccess>]
module Foo558 =
    let foo: Foo558 = Foo558.Foo Foo557.foo

    let tryGetFoo (foo: Foo558) : Foo557 option =
        match foo with
        | Foo558.Foo foo -> Some foo
        | Foo558.Bar -> None
