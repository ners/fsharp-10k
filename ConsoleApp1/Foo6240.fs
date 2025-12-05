namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6240 =
    | Foo of Foo6239
    | Bar

[<RequireQualifiedAccess>]
module Foo6240 =
    let foo: Foo6240 = Foo6240.Foo Foo6239.foo

    let tryGetFoo (foo: Foo6240) : Foo6239 option =
        match foo with
        | Foo6240.Foo foo -> Some foo
        | Foo6240.Bar -> None
