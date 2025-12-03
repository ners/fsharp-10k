namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8274 = Foo of Foo8273 | Bar

[<RequireQualifiedAccess>]
module Foo8274 =
    let foo: Foo8274 = Foo8274.Foo Foo8273.foo
