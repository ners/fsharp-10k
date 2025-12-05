namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6547 =
    | Foo of Foo6546
    | Bar

[<RequireQualifiedAccess>]
module Foo6547 =
    let foo: Foo6547 = Foo6547.Foo Foo6546.foo

    let tryGetFoo (foo: Foo6547) : Foo6546 option =
        match foo with
        | Foo6547.Foo foo -> Some foo
        | Foo6547.Bar -> None
