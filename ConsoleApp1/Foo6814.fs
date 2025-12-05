namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6814 =
    | Foo of Foo6813
    | Bar

[<RequireQualifiedAccess>]
module Foo6814 =
    let foo: Foo6814 = Foo6814.Foo Foo6813.foo

    let tryGetFoo (foo: Foo6814) : Foo6813 option =
        match foo with
        | Foo6814.Foo foo -> Some foo
        | Foo6814.Bar -> None
