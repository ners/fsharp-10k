namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6602 =
    | Foo of Foo6601
    | Bar

[<RequireQualifiedAccess>]
module Foo6602 =
    let foo: Foo6602 = Foo6602.Foo Foo6601.foo

    let tryGetFoo (foo: Foo6602) : Foo6601 option =
        match foo with
        | Foo6602.Foo foo -> Some foo
        | Foo6602.Bar -> None
