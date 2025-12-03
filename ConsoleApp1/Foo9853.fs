namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9853 = Foo of Foo9852 | Bar

[<RequireQualifiedAccess>]
module Foo9853 =
    let foo: Foo9853 = Foo9853.Foo Foo9852.foo
