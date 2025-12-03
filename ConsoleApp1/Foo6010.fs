namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6010 = Foo of Foo6009 | Bar

[<RequireQualifiedAccess>]
module Foo6010 =
    let foo: Foo6010 = Foo6010.Foo Foo6009.foo
