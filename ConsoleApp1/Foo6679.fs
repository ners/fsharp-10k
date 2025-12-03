namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6679 = Foo of Foo6678 | Bar

[<RequireQualifiedAccess>]
module Foo6679 =
    let foo: Foo6679 = Foo6679.Foo Foo6678.foo
