namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5422 =
    | Foo of Foo5421
    | Bar

[<RequireQualifiedAccess>]
module Foo5422 =
    let foo: Foo5422 = Foo5422.Foo Foo5421.foo

    let tryGetFoo (foo: Foo5422) : Foo5421 option =
        match foo with
        | Foo5422.Foo foo -> Some foo
        | Foo5422.Bar -> None
