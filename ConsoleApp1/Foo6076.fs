namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6076 = Foo of Foo6075 | Bar

[<RequireQualifiedAccess>]
module Foo6076 =
    let foo: Foo6076 = Foo6076.Foo Foo6075.foo
