namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6912 = Foo of Foo6911 | Bar

[<RequireQualifiedAccess>]
module Foo6912 =
    let foo: Foo6912 = Foo6912.Foo Foo6911.foo
