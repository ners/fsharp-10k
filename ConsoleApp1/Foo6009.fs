namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6009 = Foo of Foo6008 | Bar

[<RequireQualifiedAccess>]
module Foo6009 =
    let foo: Foo6009 = Foo6009.Foo Foo6008.foo
