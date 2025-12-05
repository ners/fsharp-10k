namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6727 =
    | Foo of Foo6726
    | Bar

[<RequireQualifiedAccess>]
module Foo6727 =
    let foo: Foo6727 = Foo6727.Foo Foo6726.foo

    let tryGetFoo (foo: Foo6727) : Foo6726 option =
        match foo with
        | Foo6727.Foo foo -> Some foo
        | Foo6727.Bar -> None
