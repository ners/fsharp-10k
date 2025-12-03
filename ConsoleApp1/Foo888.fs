namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo888 = Foo of Foo887 | Bar

[<RequireQualifiedAccess>]
module Foo888 =
    let foo: Foo888 = Foo888.Foo Foo887.foo
