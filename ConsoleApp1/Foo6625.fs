namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6625 =
    | Foo of Foo6624
    | Bar

[<RequireQualifiedAccess>]
module Foo6625 =
    let foo: Foo6625 = Foo6625.Foo Foo6624.foo

    let tryGetFoo (foo: Foo6625) : Foo6624 option =
        match foo with
        | Foo6625.Foo foo -> Some foo
        | Foo6625.Bar -> None
