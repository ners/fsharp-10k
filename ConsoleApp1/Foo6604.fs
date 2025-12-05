namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6604 =
    | Foo of Foo6603
    | Bar

[<RequireQualifiedAccess>]
module Foo6604 =
    let foo: Foo6604 = Foo6604.Foo Foo6603.foo

    let tryGetFoo (foo: Foo6604) : Foo6603 option =
        match foo with
        | Foo6604.Foo foo -> Some foo
        | Foo6604.Bar -> None
