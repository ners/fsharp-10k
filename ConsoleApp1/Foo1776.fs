namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1776 = Foo of Foo1775 | Bar

[<RequireQualifiedAccess>]
module Foo1776 =
    let foo: Foo1776 = Foo1776.Foo Foo1775.foo
