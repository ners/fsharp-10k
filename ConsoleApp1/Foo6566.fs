namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6566 =
    | Foo of Foo6565
    | Bar

[<RequireQualifiedAccess>]
module Foo6566 =
    let foo: Foo6566 = Foo6566.Foo Foo6565.foo

    let tryGetFoo (foo: Foo6566) : Foo6565 option =
        match foo with
        | Foo6566.Foo foo -> Some foo
        | Foo6566.Bar -> None
