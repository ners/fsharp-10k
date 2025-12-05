namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6911 =
    | Foo of Foo6910
    | Bar

[<RequireQualifiedAccess>]
module Foo6911 =
    let foo: Foo6911 = Foo6911.Foo Foo6910.foo

    let tryGetFoo (foo: Foo6911) : Foo6910 option =
        match foo with
        | Foo6911.Foo foo -> Some foo
        | Foo6911.Bar -> None
