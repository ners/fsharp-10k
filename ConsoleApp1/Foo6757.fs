namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6757 =
    | Foo of Foo6756
    | Bar

[<RequireQualifiedAccess>]
module Foo6757 =
    let foo: Foo6757 = Foo6757.Foo Foo6756.foo

    let tryGetFoo (foo: Foo6757) : Foo6756 option =
        match foo with
        | Foo6757.Foo foo -> Some foo
        | Foo6757.Bar -> None
