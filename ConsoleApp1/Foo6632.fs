namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6632 =
    | Foo of Foo6631
    | Bar

[<RequireQualifiedAccess>]
module Foo6632 =
    let foo: Foo6632 = Foo6632.Foo Foo6631.foo

    let tryGetFoo (foo: Foo6632) : Foo6631 option =
        match foo with
        | Foo6632.Foo foo -> Some foo
        | Foo6632.Bar -> None
