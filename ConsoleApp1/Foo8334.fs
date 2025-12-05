namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8334 =
    | Foo of Foo8333
    | Bar

[<RequireQualifiedAccess>]
module Foo8334 =
    let foo: Foo8334 = Foo8334.Foo Foo8333.foo

    let tryGetFoo (foo: Foo8334) : Foo8333 option =
        match foo with
        | Foo8334.Foo foo -> Some foo
        | Foo8334.Bar -> None
