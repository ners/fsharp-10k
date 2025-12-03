namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8905 = Foo of Foo8904 | Bar

[<RequireQualifiedAccess>]
module Foo8905 =
    let foo: Foo8905 = Foo8905.Foo Foo8904.foo
