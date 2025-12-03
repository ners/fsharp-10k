namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8852 = Foo of Foo8851 | Bar

[<RequireQualifiedAccess>]
module Foo8852 =
    let foo: Foo8852 = Foo8852.Foo Foo8851.foo
