namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6777 =
    | Foo of Foo6776
    | Bar

[<RequireQualifiedAccess>]
module Foo6777 =
    let foo: Foo6777 = Foo6777.Foo Foo6776.foo

    let tryGetFoo (foo: Foo6777) : Foo6776 option =
        match foo with
        | Foo6777.Foo foo -> Some foo
        | Foo6777.Bar -> None
