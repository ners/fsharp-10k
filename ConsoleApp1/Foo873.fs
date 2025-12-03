namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo873 = Foo of Foo872 | Bar

[<RequireQualifiedAccess>]
module Foo873 =
    let foo: Foo873 = Foo873.Foo Foo872.foo
