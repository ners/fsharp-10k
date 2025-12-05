namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6770 =
    | Foo of Foo6769
    | Bar

[<RequireQualifiedAccess>]
module Foo6770 =
    let foo: Foo6770 = Foo6770.Foo Foo6769.foo

    let tryGetFoo (foo: Foo6770) : Foo6769 option =
        match foo with
        | Foo6770.Foo foo -> Some foo
        | Foo6770.Bar -> None
