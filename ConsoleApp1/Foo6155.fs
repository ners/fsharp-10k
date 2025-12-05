namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6155 =
    | Foo of Foo6154
    | Bar

[<RequireQualifiedAccess>]
module Foo6155 =
    let foo: Foo6155 = Foo6155.Foo Foo6154.foo

    let tryGetFoo (foo: Foo6155) : Foo6154 option =
        match foo with
        | Foo6155.Foo foo -> Some foo
        | Foo6155.Bar -> None
