namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6390 =
    | Foo of Foo6389
    | Bar

[<RequireQualifiedAccess>]
module Foo6390 =
    let foo: Foo6390 = Foo6390.Foo Foo6389.foo

    let tryGetFoo (foo: Foo6390) : Foo6389 option =
        match foo with
        | Foo6390.Foo foo -> Some foo
        | Foo6390.Bar -> None
