namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6690 =
    | Foo of Foo6689
    | Bar

[<RequireQualifiedAccess>]
module Foo6690 =
    let foo: Foo6690 = Foo6690.Foo Foo6689.foo

    let tryGetFoo (foo: Foo6690) : Foo6689 option =
        match foo with
        | Foo6690.Foo foo -> Some foo
        | Foo6690.Bar -> None
