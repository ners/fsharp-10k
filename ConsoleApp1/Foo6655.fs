namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6655 =
    | Foo of Foo6654
    | Bar

[<RequireQualifiedAccess>]
module Foo6655 =
    let foo: Foo6655 = Foo6655.Foo Foo6654.foo

    let tryGetFoo (foo: Foo6655) : Foo6654 option =
        match foo with
        | Foo6655.Foo foo -> Some foo
        | Foo6655.Bar -> None
