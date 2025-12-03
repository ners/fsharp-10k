namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8849 = Foo of Foo8848 | Bar

[<RequireQualifiedAccess>]
module Foo8849 =
    let foo: Foo8849 = Foo8849.Foo Foo8848.foo
