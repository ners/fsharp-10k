namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6148 =
    | Foo of Foo6147
    | Bar

[<RequireQualifiedAccess>]
module Foo6148 =
    let foo: Foo6148 = Foo6148.Foo Foo6147.foo

    let tryGetFoo (foo: Foo6148) : Foo6147 option =
        match foo with
        | Foo6148.Foo foo -> Some foo
        | Foo6148.Bar -> None
