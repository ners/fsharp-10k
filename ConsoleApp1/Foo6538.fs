namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6538 =
    | Foo of Foo6537
    | Bar

[<RequireQualifiedAccess>]
module Foo6538 =
    let foo: Foo6538 = Foo6538.Foo Foo6537.foo

    let tryGetFoo (foo: Foo6538) : Foo6537 option =
        match foo with
        | Foo6538.Foo foo -> Some foo
        | Foo6538.Bar -> None
