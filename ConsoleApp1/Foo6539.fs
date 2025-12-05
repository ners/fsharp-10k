namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6539 =
    | Foo of Foo6538
    | Bar

[<RequireQualifiedAccess>]
module Foo6539 =
    let foo: Foo6539 = Foo6539.Foo Foo6538.foo

    let tryGetFoo (foo: Foo6539) : Foo6538 option =
        match foo with
        | Foo6539.Foo foo -> Some foo
        | Foo6539.Bar -> None
