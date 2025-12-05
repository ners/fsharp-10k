namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1776 =
    | Foo of Foo1775
    | Bar

[<RequireQualifiedAccess>]
module Foo1776 =
    let foo: Foo1776 = Foo1776.Foo Foo1775.foo

    let tryGetFoo (foo: Foo1776) : Foo1775 option =
        match foo with
        | Foo1776.Foo foo -> Some foo
        | Foo1776.Bar -> None
