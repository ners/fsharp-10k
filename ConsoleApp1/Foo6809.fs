namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6809 =
    | Foo of Foo6808
    | Bar

[<RequireQualifiedAccess>]
module Foo6809 =
    let foo: Foo6809 = Foo6809.Foo Foo6808.foo

    let tryGetFoo (foo: Foo6809) : Foo6808 option =
        match foo with
        | Foo6809.Foo foo -> Some foo
        | Foo6809.Bar -> None
