namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6860 = Foo of Foo6859 | Bar

[<RequireQualifiedAccess>]
module Foo6860 =
    let foo: Foo6860 = Foo6860.Foo Foo6859.foo
