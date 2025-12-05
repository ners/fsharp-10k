namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6756 =
    | Foo of Foo6755
    | Bar

[<RequireQualifiedAccess>]
module Foo6756 =
    let foo: Foo6756 = Foo6756.Foo Foo6755.foo

    let tryGetFoo (foo: Foo6756) : Foo6755 option =
        match foo with
        | Foo6756.Foo foo -> Some foo
        | Foo6756.Bar -> None
