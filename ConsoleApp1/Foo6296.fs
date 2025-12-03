namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6296 = Foo of Foo6295 | Bar

[<RequireQualifiedAccess>]
module Foo6296 =
    let foo: Foo6296 = Foo6296.Foo Foo6295.foo
