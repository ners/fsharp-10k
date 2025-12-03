namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8815 = Foo of Foo8814 | Bar

[<RequireQualifiedAccess>]
module Foo8815 =
    let foo: Foo8815 = Foo8815.Foo Foo8814.foo
