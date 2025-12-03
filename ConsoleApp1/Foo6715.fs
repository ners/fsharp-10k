namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6715 = Foo of Foo6714 | Bar

[<RequireQualifiedAccess>]
module Foo6715 =
    let foo: Foo6715 = Foo6715.Foo Foo6714.foo
