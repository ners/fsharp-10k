namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6681 =
    | Foo of Foo6680
    | Bar

[<RequireQualifiedAccess>]
module Foo6681 =
    let foo: Foo6681 = Foo6681.Foo Foo6680.foo

    let tryGetFoo (foo: Foo6681) : Foo6680 option =
        match foo with
        | Foo6681.Foo foo -> Some foo
        | Foo6681.Bar -> None
