namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8043 = Foo of Foo8042 | Bar

[<RequireQualifiedAccess>]
module Foo8043 =
    let foo: Foo8043 = Foo8043.Foo Foo8042.foo
