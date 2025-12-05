namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2354 =
    | Foo of Foo2353
    | Bar

[<RequireQualifiedAccess>]
module Foo2354 =
    let foo: Foo2354 = Foo2354.Foo Foo2353.foo

    let tryGetFoo (foo: Foo2354) : Foo2353 option =
        match foo with
        | Foo2354.Foo foo -> Some foo
        | Foo2354.Bar -> None
