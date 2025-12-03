namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8873 = Foo of Foo8872 | Bar

[<RequireQualifiedAccess>]
module Foo8873 =
    let foo: Foo8873 = Foo8873.Foo Foo8872.foo
