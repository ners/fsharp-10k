namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6776 =
    | Foo of Foo6775
    | Bar

[<RequireQualifiedAccess>]
module Foo6776 =
    let foo: Foo6776 = Foo6776.Foo Foo6775.foo

    let tryGetFoo (foo: Foo6776) : Foo6775 option =
        match foo with
        | Foo6776.Foo foo -> Some foo
        | Foo6776.Bar -> None
