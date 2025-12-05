namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6820 =
    | Foo of Foo6819
    | Bar

[<RequireQualifiedAccess>]
module Foo6820 =
    let foo: Foo6820 = Foo6820.Foo Foo6819.foo

    let tryGetFoo (foo: Foo6820) : Foo6819 option =
        match foo with
        | Foo6820.Foo foo -> Some foo
        | Foo6820.Bar -> None
