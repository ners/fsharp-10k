namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6724 =
    | Foo of Foo6723
    | Bar

[<RequireQualifiedAccess>]
module Foo6724 =
    let foo: Foo6724 = Foo6724.Foo Foo6723.foo

    let tryGetFoo (foo: Foo6724) : Foo6723 option =
        match foo with
        | Foo6724.Foo foo -> Some foo
        | Foo6724.Bar -> None
