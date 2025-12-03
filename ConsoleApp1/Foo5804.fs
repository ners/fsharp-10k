namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5804 = Foo of Foo5803 | Bar

[<RequireQualifiedAccess>]
module Foo5804 =
    let foo: Foo5804 = Foo5804.Foo Foo5803.foo
