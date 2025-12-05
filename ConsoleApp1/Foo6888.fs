namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6888 =
    | Foo of Foo6887
    | Bar

[<RequireQualifiedAccess>]
module Foo6888 =
    let foo: Foo6888 = Foo6888.Foo Foo6887.foo

    let tryGetFoo (foo: Foo6888) : Foo6887 option =
        match foo with
        | Foo6888.Foo foo -> Some foo
        | Foo6888.Bar -> None
