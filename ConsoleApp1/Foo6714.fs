namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6714 = Foo of Foo6713 | Bar

[<RequireQualifiedAccess>]
module Foo6714 =
    let foo: Foo6714 = Foo6714.Foo Foo6713.foo
