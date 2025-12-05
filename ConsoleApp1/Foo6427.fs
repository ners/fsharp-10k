namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6427 =
    | Foo of Foo6426
    | Bar

[<RequireQualifiedAccess>]
module Foo6427 =
    let foo: Foo6427 = Foo6427.Foo Foo6426.foo

    let tryGetFoo (foo: Foo6427) : Foo6426 option =
        match foo with
        | Foo6427.Foo foo -> Some foo
        | Foo6427.Bar -> None
