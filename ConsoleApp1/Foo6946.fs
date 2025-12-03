namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6946 = Foo of Foo6945 | Bar

[<RequireQualifiedAccess>]
module Foo6946 =
    let foo: Foo6946 = Foo6946.Foo Foo6945.foo
