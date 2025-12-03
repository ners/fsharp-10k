namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6670 = Foo of Foo6669 | Bar

[<RequireQualifiedAccess>]
module Foo6670 =
    let foo: Foo6670 = Foo6670.Foo Foo6669.foo
