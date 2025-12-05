namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1710 =
    | Foo of Foo1709
    | Bar

[<RequireQualifiedAccess>]
module Foo1710 =
    let foo: Foo1710 = Foo1710.Foo Foo1709.foo

    let tryGetFoo (foo: Foo1710) : Foo1709 option =
        match foo with
        | Foo1710.Foo foo -> Some foo
        | Foo1710.Bar -> None
