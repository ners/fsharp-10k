namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6526 =
    | Foo of Foo6525
    | Bar

[<RequireQualifiedAccess>]
module Foo6526 =
    let foo: Foo6526 = Foo6526.Foo Foo6525.foo

    let tryGetFoo (foo: Foo6526) : Foo6525 option =
        match foo with
        | Foo6526.Foo foo -> Some foo
        | Foo6526.Bar -> None
