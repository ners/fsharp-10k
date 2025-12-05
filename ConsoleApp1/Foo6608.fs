namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6608 =
    | Foo of Foo6607
    | Bar

[<RequireQualifiedAccess>]
module Foo6608 =
    let foo: Foo6608 = Foo6608.Foo Foo6607.foo

    let tryGetFoo (foo: Foo6608) : Foo6607 option =
        match foo with
        | Foo6608.Foo foo -> Some foo
        | Foo6608.Bar -> None
