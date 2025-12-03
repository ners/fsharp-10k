namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6901 = Foo of Foo6900 | Bar

[<RequireQualifiedAccess>]
module Foo6901 =
    let foo: Foo6901 = Foo6901.Foo Foo6900.foo
