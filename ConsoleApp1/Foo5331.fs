namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5331 =
    | Foo of Foo5330
    | Bar

[<RequireQualifiedAccess>]
module Foo5331 =
    let foo: Foo5331 = Foo5331.Foo Foo5330.foo

    let tryGetFoo (foo: Foo5331) : Foo5330 option =
        match foo with
        | Foo5331.Foo foo -> Some foo
        | Foo5331.Bar -> None
