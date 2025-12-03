namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1777 = Foo of Foo1776 | Bar

[<RequireQualifiedAccess>]
module Foo1777 =
    let foo: Foo1777 = Foo1777.Foo Foo1776.foo
