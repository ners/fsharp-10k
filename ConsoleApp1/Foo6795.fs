namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6795 =
    | Foo of Foo6794
    | Bar

[<RequireQualifiedAccess>]
module Foo6795 =
    let foo: Foo6795 = Foo6795.Foo Foo6794.foo

    let tryGetFoo (foo: Foo6795) : Foo6794 option =
        match foo with
        | Foo6795.Foo foo -> Some foo
        | Foo6795.Bar -> None
