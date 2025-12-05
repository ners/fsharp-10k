namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6886 =
    | Foo of Foo6885
    | Bar

[<RequireQualifiedAccess>]
module Foo6886 =
    let foo: Foo6886 = Foo6886.Foo Foo6885.foo

    let tryGetFoo (foo: Foo6886) : Foo6885 option =
        match foo with
        | Foo6886.Foo foo -> Some foo
        | Foo6886.Bar -> None
