namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6799 =
    | Foo of Foo6798
    | Bar

[<RequireQualifiedAccess>]
module Foo6799 =
    let foo: Foo6799 = Foo6799.Foo Foo6798.foo

    let tryGetFoo (foo: Foo6799) : Foo6798 option =
        match foo with
        | Foo6799.Foo foo -> Some foo
        | Foo6799.Bar -> None
