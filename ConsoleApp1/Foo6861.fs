namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6861 = Foo of Foo6860 | Bar

[<RequireQualifiedAccess>]
module Foo6861 =
    let foo: Foo6861 = Foo6861.Foo Foo6860.foo
