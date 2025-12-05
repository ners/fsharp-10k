namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6048 =
    | Foo of Foo6047
    | Bar

[<RequireQualifiedAccess>]
module Foo6048 =
    let foo: Foo6048 = Foo6048.Foo Foo6047.foo

    let tryGetFoo (foo: Foo6048) : Foo6047 option =
        match foo with
        | Foo6048.Foo foo -> Some foo
        | Foo6048.Bar -> None
