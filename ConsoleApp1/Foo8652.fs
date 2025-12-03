namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8652 = Foo of Foo8651 | Bar

[<RequireQualifiedAccess>]
module Foo8652 =
    let foo: Foo8652 = Foo8652.Foo Foo8651.foo
