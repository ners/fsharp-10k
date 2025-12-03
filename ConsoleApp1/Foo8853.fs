namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8853 = Foo of Foo8852 | Bar

[<RequireQualifiedAccess>]
module Foo8853 =
    let foo: Foo8853 = Foo8853.Foo Foo8852.foo
