namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6168 =
    | Foo of Foo6167
    | Bar

[<RequireQualifiedAccess>]
module Foo6168 =
    let foo: Foo6168 = Foo6168.Foo Foo6167.foo

    let tryGetFoo (foo: Foo6168) : Foo6167 option =
        match foo with
        | Foo6168.Foo foo -> Some foo
        | Foo6168.Bar -> None
