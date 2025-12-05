namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6771 =
    | Foo of Foo6770
    | Bar

[<RequireQualifiedAccess>]
module Foo6771 =
    let foo: Foo6771 = Foo6771.Foo Foo6770.foo

    let tryGetFoo (foo: Foo6771) : Foo6770 option =
        match foo with
        | Foo6771.Foo foo -> Some foo
        | Foo6771.Bar -> None
