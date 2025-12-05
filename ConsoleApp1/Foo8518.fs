namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8518 =
    | Foo of Foo8517
    | Bar

[<RequireQualifiedAccess>]
module Foo8518 =
    let foo: Foo8518 = Foo8518.Foo Foo8517.foo

    let tryGetFoo (foo: Foo8518) : Foo8517 option =
        match foo with
        | Foo8518.Foo foo -> Some foo
        | Foo8518.Bar -> None
