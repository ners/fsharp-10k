namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6104 =
    | Foo of Foo6103
    | Bar

[<RequireQualifiedAccess>]
module Foo6104 =
    let foo: Foo6104 = Foo6104.Foo Foo6103.foo

    let tryGetFoo (foo: Foo6104) : Foo6103 option =
        match foo with
        | Foo6104.Foo foo -> Some foo
        | Foo6104.Bar -> None
