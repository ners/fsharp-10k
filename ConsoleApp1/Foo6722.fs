namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6722 =
    | Foo of Foo6721
    | Bar

[<RequireQualifiedAccess>]
module Foo6722 =
    let foo: Foo6722 = Foo6722.Foo Foo6721.foo

    let tryGetFoo (foo: Foo6722) : Foo6721 option =
        match foo with
        | Foo6722.Foo foo -> Some foo
        | Foo6722.Bar -> None
