namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6540 =
    | Foo of Foo6539
    | Bar

[<RequireQualifiedAccess>]
module Foo6540 =
    let foo: Foo6540 = Foo6540.Foo Foo6539.foo

    let tryGetFoo (foo: Foo6540) : Foo6539 option =
        match foo with
        | Foo6540.Foo foo -> Some foo
        | Foo6540.Bar -> None
