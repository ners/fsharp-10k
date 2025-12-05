namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6134 =
    | Foo of Foo6133
    | Bar

[<RequireQualifiedAccess>]
module Foo6134 =
    let foo: Foo6134 = Foo6134.Foo Foo6133.foo

    let tryGetFoo (foo: Foo6134) : Foo6133 option =
        match foo with
        | Foo6134.Foo foo -> Some foo
        | Foo6134.Bar -> None
