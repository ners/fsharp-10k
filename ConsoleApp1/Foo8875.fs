namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8875 = Foo of Foo8874 | Bar

[<RequireQualifiedAccess>]
module Foo8875 =
    let foo: Foo8875 = Foo8875.Foo Foo8874.foo
