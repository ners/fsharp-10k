namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6174 = Foo of Foo6173 | Bar

[<RequireQualifiedAccess>]
module Foo6174 =
    let foo: Foo6174 = Foo6174.Foo Foo6173.foo
