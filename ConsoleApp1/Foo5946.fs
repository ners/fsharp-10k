namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5946 = Foo of Foo5945 | Bar

[<RequireQualifiedAccess>]
module Foo5946 =
    let foo: Foo5946 = Foo5946.Foo Foo5945.foo
