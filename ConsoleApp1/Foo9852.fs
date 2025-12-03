namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9852 = Foo of Foo9851 | Bar

[<RequireQualifiedAccess>]
module Foo9852 =
    let foo: Foo9852 = Foo9852.Foo Foo9851.foo
