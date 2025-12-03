namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6760 = Foo of Foo6759 | Bar

[<RequireQualifiedAccess>]
module Foo6760 =
    let foo: Foo6760 = Foo6760.Foo Foo6759.foo
