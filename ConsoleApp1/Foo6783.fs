namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6783 =
    | Foo of Foo6782
    | Bar

[<RequireQualifiedAccess>]
module Foo6783 =
    let foo: Foo6783 = Foo6783.Foo Foo6782.foo

    let tryGetFoo (foo: Foo6783) : Foo6782 option =
        match foo with
        | Foo6783.Foo foo -> Some foo
        | Foo6783.Bar -> None
