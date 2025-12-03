namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6929 = Foo of Foo6928 | Bar

[<RequireQualifiedAccess>]
module Foo6929 =
    let foo: Foo6929 = Foo6929.Foo Foo6928.foo
