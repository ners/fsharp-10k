namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6224 =
    | Foo of Foo6223
    | Bar

[<RequireQualifiedAccess>]
module Foo6224 =
    let foo: Foo6224 = Foo6224.Foo Foo6223.foo

    let tryGetFoo (foo: Foo6224) : Foo6223 option =
        match foo with
        | Foo6224.Foo foo -> Some foo
        | Foo6224.Bar -> None
