namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6862 = Foo of Foo6861 | Bar

[<RequireQualifiedAccess>]
module Foo6862 =
    let foo: Foo6862 = Foo6862.Foo Foo6861.foo
