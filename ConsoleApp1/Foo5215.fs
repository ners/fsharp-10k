namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5215 =
    | Foo of Foo5214
    | Bar

[<RequireQualifiedAccess>]
module Foo5215 =
    let foo: Foo5215 = Foo5215.Foo Foo5214.foo

    let tryGetFoo (foo: Foo5215) : Foo5214 option =
        match foo with
        | Foo5215.Foo foo -> Some foo
        | Foo5215.Bar -> None
