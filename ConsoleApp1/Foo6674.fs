namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6674 = Foo of Foo6673 | Bar

[<RequireQualifiedAccess>]
module Foo6674 =
    let foo: Foo6674 = Foo6674.Foo Foo6673.foo
