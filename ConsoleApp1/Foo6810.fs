namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6810 =
    | Foo of Foo6809
    | Bar

[<RequireQualifiedAccess>]
module Foo6810 =
    let foo: Foo6810 = Foo6810.Foo Foo6809.foo

    let tryGetFoo (foo: Foo6810) : Foo6809 option =
        match foo with
        | Foo6810.Foo foo -> Some foo
        | Foo6810.Bar -> None
