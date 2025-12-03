namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8927 = Foo of Foo8926 | Bar

[<RequireQualifiedAccess>]
module Foo8927 =
    let foo: Foo8927 = Foo8927.Foo Foo8926.foo
