namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2680 =
    | Foo of Foo2679
    | Bar

[<RequireQualifiedAccess>]
module Foo2680 =
    let foo: Foo2680 = Foo2680.Foo Foo2679.foo

    let tryGetFoo (foo: Foo2680) : Foo2679 option =
        match foo with
        | Foo2680.Foo foo -> Some foo
        | Foo2680.Bar -> None
