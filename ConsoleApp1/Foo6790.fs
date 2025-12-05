namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6790 =
    | Foo of Foo6789
    | Bar

[<RequireQualifiedAccess>]
module Foo6790 =
    let foo: Foo6790 = Foo6790.Foo Foo6789.foo

    let tryGetFoo (foo: Foo6790) : Foo6789 option =
        match foo with
        | Foo6790.Foo foo -> Some foo
        | Foo6790.Bar -> None
