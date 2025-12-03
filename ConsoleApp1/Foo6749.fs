namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6749 = Foo of Foo6748 | Bar

[<RequireQualifiedAccess>]
module Foo6749 =
    let foo: Foo6749 = Foo6749.Foo Foo6748.foo
