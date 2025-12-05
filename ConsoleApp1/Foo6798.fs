namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6798 =
    | Foo of Foo6797
    | Bar

[<RequireQualifiedAccess>]
module Foo6798 =
    let foo: Foo6798 = Foo6798.Foo Foo6797.foo

    let tryGetFoo (foo: Foo6798) : Foo6797 option =
        match foo with
        | Foo6798.Foo foo -> Some foo
        | Foo6798.Bar -> None
