namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6567 =
    | Foo of Foo6566
    | Bar

[<RequireQualifiedAccess>]
module Foo6567 =
    let foo: Foo6567 = Foo6567.Foo Foo6566.foo

    let tryGetFoo (foo: Foo6567) : Foo6566 option =
        match foo with
        | Foo6567.Foo foo -> Some foo
        | Foo6567.Bar -> None
