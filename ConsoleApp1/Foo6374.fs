namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6374 =
    | Foo of Foo6373
    | Bar

[<RequireQualifiedAccess>]
module Foo6374 =
    let foo: Foo6374 = Foo6374.Foo Foo6373.foo

    let tryGetFoo (foo: Foo6374) : Foo6373 option =
        match foo with
        | Foo6374.Foo foo -> Some foo
        | Foo6374.Bar -> None
