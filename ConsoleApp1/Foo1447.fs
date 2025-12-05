namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1447 =
    | Foo of Foo1446
    | Bar

[<RequireQualifiedAccess>]
module Foo1447 =
    let foo: Foo1447 = Foo1447.Foo Foo1446.foo

    let tryGetFoo (foo: Foo1447) : Foo1446 option =
        match foo with
        | Foo1447.Foo foo -> Some foo
        | Foo1447.Bar -> None
