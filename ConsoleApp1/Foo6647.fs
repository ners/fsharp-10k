namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6647 =
    | Foo of Foo6646
    | Bar

[<RequireQualifiedAccess>]
module Foo6647 =
    let foo: Foo6647 = Foo6647.Foo Foo6646.foo

    let tryGetFoo (foo: Foo6647) : Foo6646 option =
        match foo with
        | Foo6647.Foo foo -> Some foo
        | Foo6647.Bar -> None
