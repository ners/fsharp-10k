namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6345 =
    | Foo of Foo6344
    | Bar

[<RequireQualifiedAccess>]
module Foo6345 =
    let foo: Foo6345 = Foo6345.Foo Foo6344.foo

    let tryGetFoo (foo: Foo6345) : Foo6344 option =
        match foo with
        | Foo6345.Foo foo -> Some foo
        | Foo6345.Bar -> None
