namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6824 =
    | Foo of Foo6823
    | Bar

[<RequireQualifiedAccess>]
module Foo6824 =
    let foo: Foo6824 = Foo6824.Foo Foo6823.foo

    let tryGetFoo (foo: Foo6824) : Foo6823 option =
        match foo with
        | Foo6824.Foo foo -> Some foo
        | Foo6824.Bar -> None
