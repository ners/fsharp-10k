namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6772 =
    | Foo of Foo6771
    | Bar

[<RequireQualifiedAccess>]
module Foo6772 =
    let foo: Foo6772 = Foo6772.Foo Foo6771.foo

    let tryGetFoo (foo: Foo6772) : Foo6771 option =
        match foo with
        | Foo6772.Foo foo -> Some foo
        | Foo6772.Bar -> None
