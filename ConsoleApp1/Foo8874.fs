namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8874 = Foo of Foo8873 | Bar

[<RequireQualifiedAccess>]
module Foo8874 =
    let foo: Foo8874 = Foo8874.Foo Foo8873.foo
