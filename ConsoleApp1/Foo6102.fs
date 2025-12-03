namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6102 = Foo of Foo6101 | Bar

[<RequireQualifiedAccess>]
module Foo6102 =
    let foo: Foo6102 = Foo6102.Foo Foo6101.foo
