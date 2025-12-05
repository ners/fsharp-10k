namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6815 =
    | Foo of Foo6814
    | Bar

[<RequireQualifiedAccess>]
module Foo6815 =
    let foo: Foo6815 = Foo6815.Foo Foo6814.foo

    let tryGetFoo (foo: Foo6815) : Foo6814 option =
        match foo with
        | Foo6815.Foo foo -> Some foo
        | Foo6815.Bar -> None
