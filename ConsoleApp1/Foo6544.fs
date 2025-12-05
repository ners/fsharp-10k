namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6544 =
    | Foo of Foo6543
    | Bar

[<RequireQualifiedAccess>]
module Foo6544 =
    let foo: Foo6544 = Foo6544.Foo Foo6543.foo

    let tryGetFoo (foo: Foo6544) : Foo6543 option =
        match foo with
        | Foo6544.Foo foo -> Some foo
        | Foo6544.Bar -> None
