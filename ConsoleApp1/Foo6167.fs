namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6167 =
    | Foo of Foo6166
    | Bar

[<RequireQualifiedAccess>]
module Foo6167 =
    let foo: Foo6167 = Foo6167.Foo Foo6166.foo

    let tryGetFoo (foo: Foo6167) : Foo6166 option =
        match foo with
        | Foo6167.Foo foo -> Some foo
        | Foo6167.Bar -> None
