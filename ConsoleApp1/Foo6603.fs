namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6603 =
    | Foo of Foo6602
    | Bar

[<RequireQualifiedAccess>]
module Foo6603 =
    let foo: Foo6603 = Foo6603.Foo Foo6602.foo

    let tryGetFoo (foo: Foo6603) : Foo6602 option =
        match foo with
        | Foo6603.Foo foo -> Some foo
        | Foo6603.Bar -> None
