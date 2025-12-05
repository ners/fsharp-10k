namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6428 =
    | Foo of Foo6427
    | Bar

[<RequireQualifiedAccess>]
module Foo6428 =
    let foo: Foo6428 = Foo6428.Foo Foo6427.foo

    let tryGetFoo (foo: Foo6428) : Foo6427 option =
        match foo with
        | Foo6428.Foo foo -> Some foo
        | Foo6428.Bar -> None
