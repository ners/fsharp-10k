namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5852 = Foo of Foo5851 | Bar

[<RequireQualifiedAccess>]
module Foo5852 =
    let foo: Foo5852 = Foo5852.Foo Foo5851.foo
