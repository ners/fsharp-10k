namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6077 = Foo of Foo6076 | Bar

[<RequireQualifiedAccess>]
module Foo6077 =
    let foo: Foo6077 = Foo6077.Foo Foo6076.foo
