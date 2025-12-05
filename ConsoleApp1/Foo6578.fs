namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6578 =
    | Foo of Foo6577
    | Bar

[<RequireQualifiedAccess>]
module Foo6578 =
    let foo: Foo6578 = Foo6578.Foo Foo6577.foo

    let tryGetFoo (foo: Foo6578) : Foo6577 option =
        match foo with
        | Foo6578.Foo foo -> Some foo
        | Foo6578.Bar -> None
