namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6758 = Foo of Foo6757 | Bar

[<RequireQualifiedAccess>]
module Foo6758 =
    let foo: Foo6758 = Foo6758.Foo Foo6757.foo
