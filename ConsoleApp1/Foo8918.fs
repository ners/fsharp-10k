namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8918 = Foo of Foo8917 | Bar

[<RequireQualifiedAccess>]
module Foo8918 =
    let foo: Foo8918 = Foo8918.Foo Foo8917.foo
