namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6737 = Foo of Foo6736 | Bar

[<RequireQualifiedAccess>]
module Foo6737 =
    let foo: Foo6737 = Foo6737.Foo Foo6736.foo
