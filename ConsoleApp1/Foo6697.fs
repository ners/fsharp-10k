namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6697 =
    | Foo of Foo6696
    | Bar

[<RequireQualifiedAccess>]
module Foo6697 =
    let foo: Foo6697 = Foo6697.Foo Foo6696.foo

    let tryGetFoo (foo: Foo6697) : Foo6696 option =
        match foo with
        | Foo6697.Foo foo -> Some foo
        | Foo6697.Bar -> None
