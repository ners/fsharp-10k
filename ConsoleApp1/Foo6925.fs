namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6925 =
    | Foo of Foo6924
    | Bar

[<RequireQualifiedAccess>]
module Foo6925 =
    let foo: Foo6925 = Foo6925.Foo Foo6924.foo

    let tryGetFoo (foo: Foo6925) : Foo6924 option =
        match foo with
        | Foo6925.Foo foo -> Some foo
        | Foo6925.Bar -> None
