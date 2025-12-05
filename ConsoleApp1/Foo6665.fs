namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6665 =
    | Foo of Foo6664
    | Bar

[<RequireQualifiedAccess>]
module Foo6665 =
    let foo: Foo6665 = Foo6665.Foo Foo6664.foo

    let tryGetFoo (foo: Foo6665) : Foo6664 option =
        match foo with
        | Foo6665.Foo foo -> Some foo
        | Foo6665.Bar -> None
