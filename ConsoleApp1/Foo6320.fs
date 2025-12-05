namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6320 =
    | Foo of Foo6319
    | Bar

[<RequireQualifiedAccess>]
module Foo6320 =
    let foo: Foo6320 = Foo6320.Foo Foo6319.foo

    let tryGetFoo (foo: Foo6320) : Foo6319 option =
        match foo with
        | Foo6320.Foo foo -> Some foo
        | Foo6320.Bar -> None
