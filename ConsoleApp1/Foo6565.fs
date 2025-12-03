namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6565 = Foo of Foo6564 | Bar

[<RequireQualifiedAccess>]
module Foo6565 =
    let foo: Foo6565 = Foo6565.Foo Foo6564.foo
