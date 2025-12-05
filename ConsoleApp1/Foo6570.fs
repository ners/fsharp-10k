namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6570 =
    | Foo of Foo6569
    | Bar

[<RequireQualifiedAccess>]
module Foo6570 =
    let foo: Foo6570 = Foo6570.Foo Foo6569.foo

    let tryGetFoo (foo: Foo6570) : Foo6569 option =
        match foo with
        | Foo6570.Foo foo -> Some foo
        | Foo6570.Bar -> None
