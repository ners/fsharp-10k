namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6122 =
    | Foo of Foo6121
    | Bar

[<RequireQualifiedAccess>]
module Foo6122 =
    let foo: Foo6122 = Foo6122.Foo Foo6121.foo

    let tryGetFoo (foo: Foo6122) : Foo6121 option =
        match foo with
        | Foo6122.Foo foo -> Some foo
        | Foo6122.Bar -> None
