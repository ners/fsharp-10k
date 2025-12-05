namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6215 =
    | Foo of Foo6214
    | Bar

[<RequireQualifiedAccess>]
module Foo6215 =
    let foo: Foo6215 = Foo6215.Foo Foo6214.foo

    let tryGetFoo (foo: Foo6215) : Foo6214 option =
        match foo with
        | Foo6215.Foo foo -> Some foo
        | Foo6215.Bar -> None
