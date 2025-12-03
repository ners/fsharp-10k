namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6759 = Foo of Foo6758 | Bar

[<RequireQualifiedAccess>]
module Foo6759 =
    let foo: Foo6759 = Foo6759.Foo Foo6758.foo
