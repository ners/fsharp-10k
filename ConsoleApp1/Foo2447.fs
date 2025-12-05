namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2447 =
    | Foo of Foo2446
    | Bar

[<RequireQualifiedAccess>]
module Foo2447 =
    let foo: Foo2447 = Foo2447.Foo Foo2446.foo

    let tryGetFoo (foo: Foo2447) : Foo2446 option =
        match foo with
        | Foo2447.Foo foo -> Some foo
        | Foo2447.Bar -> None
