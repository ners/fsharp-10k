namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6883 =
    | Foo of Foo6882
    | Bar

[<RequireQualifiedAccess>]
module Foo6883 =
    let foo: Foo6883 = Foo6883.Foo Foo6882.foo

    let tryGetFoo (foo: Foo6883) : Foo6882 option =
        match foo with
        | Foo6883.Foo foo -> Some foo
        | Foo6883.Bar -> None
