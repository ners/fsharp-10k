namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6721 =
    | Foo of Foo6720
    | Bar

[<RequireQualifiedAccess>]
module Foo6721 =
    let foo: Foo6721 = Foo6721.Foo Foo6720.foo

    let tryGetFoo (foo: Foo6721) : Foo6720 option =
        match foo with
        | Foo6721.Foo foo -> Some foo
        | Foo6721.Bar -> None
