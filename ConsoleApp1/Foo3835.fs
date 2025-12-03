namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3835 = Foo of Foo3834 | Bar

[<RequireQualifiedAccess>]
module Foo3835 =
    let foo: Foo3835 = Foo3835.Foo Foo3834.foo
