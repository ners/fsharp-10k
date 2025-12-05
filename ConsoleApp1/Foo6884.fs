namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6884 =
    | Foo of Foo6883
    | Bar

[<RequireQualifiedAccess>]
module Foo6884 =
    let foo: Foo6884 = Foo6884.Foo Foo6883.foo

    let tryGetFoo (foo: Foo6884) : Foo6883 option =
        match foo with
        | Foo6884.Foo foo -> Some foo
        | Foo6884.Bar -> None
