namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6495 =
    | Foo of Foo6494
    | Bar

[<RequireQualifiedAccess>]
module Foo6495 =
    let foo: Foo6495 = Foo6495.Foo Foo6494.foo

    let tryGetFoo (foo: Foo6495) : Foo6494 option =
        match foo with
        | Foo6495.Foo foo -> Some foo
        | Foo6495.Bar -> None
