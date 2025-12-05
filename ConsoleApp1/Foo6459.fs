namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6459 =
    | Foo of Foo6458
    | Bar

[<RequireQualifiedAccess>]
module Foo6459 =
    let foo: Foo6459 = Foo6459.Foo Foo6458.foo

    let tryGetFoo (foo: Foo6459) : Foo6458 option =
        match foo with
        | Foo6459.Foo foo -> Some foo
        | Foo6459.Bar -> None
