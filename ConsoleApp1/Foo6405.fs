namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6405 =
    | Foo of Foo6404
    | Bar

[<RequireQualifiedAccess>]
module Foo6405 =
    let foo: Foo6405 = Foo6405.Foo Foo6404.foo

    let tryGetFoo (foo: Foo6405) : Foo6404 option =
        match foo with
        | Foo6405.Foo foo -> Some foo
        | Foo6405.Bar -> None
