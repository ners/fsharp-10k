namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6675 = Foo of Foo6674 | Bar

[<RequireQualifiedAccess>]
module Foo6675 =
    let foo: Foo6675 = Foo6675.Foo Foo6674.foo
