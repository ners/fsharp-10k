namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5853 = Foo of Foo5852 | Bar

[<RequireQualifiedAccess>]
module Foo5853 =
    let foo: Foo5853 = Foo5853.Foo Foo5852.foo
