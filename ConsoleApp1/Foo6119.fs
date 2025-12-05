namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6119 =
    | Foo of Foo6118
    | Bar

[<RequireQualifiedAccess>]
module Foo6119 =
    let foo: Foo6119 = Foo6119.Foo Foo6118.foo

    let tryGetFoo (foo: Foo6119) : Foo6118 option =
        match foo with
        | Foo6119.Foo foo -> Some foo
        | Foo6119.Bar -> None
