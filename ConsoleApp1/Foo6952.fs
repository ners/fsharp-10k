namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6952 = Foo of Foo6951 | Bar

[<RequireQualifiedAccess>]
module Foo6952 =
    let foo: Foo6952 = Foo6952.Foo Foo6951.foo
