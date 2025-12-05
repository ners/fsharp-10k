namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6223 =
    | Foo of Foo6222
    | Bar

[<RequireQualifiedAccess>]
module Foo6223 =
    let foo: Foo6223 = Foo6223.Foo Foo6222.foo

    let tryGetFoo (foo: Foo6223) : Foo6222 option =
        match foo with
        | Foo6223.Foo foo -> Some foo
        | Foo6223.Bar -> None
