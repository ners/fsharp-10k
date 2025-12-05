namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6892 =
    | Foo of Foo6891
    | Bar

[<RequireQualifiedAccess>]
module Foo6892 =
    let foo: Foo6892 = Foo6892.Foo Foo6891.foo

    let tryGetFoo (foo: Foo6892) : Foo6891 option =
        match foo with
        | Foo6892.Foo foo -> Some foo
        | Foo6892.Bar -> None
