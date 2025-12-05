namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6687 =
    | Foo of Foo6686
    | Bar

[<RequireQualifiedAccess>]
module Foo6687 =
    let foo: Foo6687 = Foo6687.Foo Foo6686.foo

    let tryGetFoo (foo: Foo6687) : Foo6686 option =
        match foo with
        | Foo6687.Foo foo -> Some foo
        | Foo6687.Bar -> None
