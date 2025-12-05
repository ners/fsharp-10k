namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6840 =
    | Foo of Foo6839
    | Bar

[<RequireQualifiedAccess>]
module Foo6840 =
    let foo: Foo6840 = Foo6840.Foo Foo6839.foo

    let tryGetFoo (foo: Foo6840) : Foo6839 option =
        match foo with
        | Foo6840.Foo foo -> Some foo
        | Foo6840.Bar -> None
