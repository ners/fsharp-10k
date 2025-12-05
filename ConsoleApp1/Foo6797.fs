namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6797 =
    | Foo of Foo6796
    | Bar

[<RequireQualifiedAccess>]
module Foo6797 =
    let foo: Foo6797 = Foo6797.Foo Foo6796.foo

    let tryGetFoo (foo: Foo6797) : Foo6796 option =
        match foo with
        | Foo6797.Foo foo -> Some foo
        | Foo6797.Bar -> None
