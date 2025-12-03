namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6806 = Foo of Foo6805 | Bar

[<RequireQualifiedAccess>]
module Foo6806 =
    let foo: Foo6806 = Foo6806.Foo Foo6805.foo
