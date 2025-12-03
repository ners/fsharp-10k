namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6793 = Foo of Foo6792 | Bar

[<RequireQualifiedAccess>]
module Foo6793 =
    let foo: Foo6793 = Foo6793.Foo Foo6792.foo
